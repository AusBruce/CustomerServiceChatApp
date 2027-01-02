using System.Diagnostics;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace CustomerServiceChat.Web;

internal static class HttpSafety
{
    private const string CorrelationHeader = "X-Correlation-ID";

    internal static void AddHttpSafety(this WebApplicationBuilder builder)
    {
        var settings = builder.Configuration.GetSection("HttpSafety");
        int maxBody = Limit(settings["MaxBodyBytes"], 64 * 1024);
        int permits = Limit(settings["RequestsPerMinute"], 120);
        string[] origins = settings.GetSection("AllowedOrigins").Get<string[]>() ?? [];
        foreach (string origin in origins)
        {
            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
                uri.GetLeftPart(UriPartial.Authority) != origin || uri.UserInfo.Length != 0 ||
                origin.Contains('*'))
                throw new InvalidOperationException("Configure exact HTTPS origins only.");
        }

        // Default framework diagnostics can record raw paths, query strings and model binding input.
        builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
        builder.Logging.AddFilter("Microsoft.AspNetCore.Routing", LogLevel.Warning);
        builder.Logging.AddFilter("Microsoft.AspNetCore.Mvc", LogLevel.Warning);
        builder.Logging.AddFilter("Microsoft.AspNetCore.Cors", LogLevel.Warning);
        builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = maxBody);
        builder.Services.AddSingleton(new RequestPolicy(maxBody, origins));
        builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(origins)
            .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
            .WithHeaders("Content-Type")
            .WithExposedHeaders(CorrelationHeader, "Retry-After")));
        builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
        {
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = SafeProblems.Validation;
        });
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, (string, int)>(context =>
            {
                // Bound partitions even for unknown paths and large source address ranges.
                // Peers sharing a bucket also share the quota. Forwarded headers aren't trusted.
                int bucket = (context.Connection.RemoteIpAddress?.GetHashCode() ?? 0) & 1023;
                return RateLimitPartition.GetFixedWindowLimiter((Route(context), bucket), _ => new()
                {
                    PermitLimit = permits,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                });
            });
            options.OnRejected = (rejection, _) =>
            {
                rejection.HttpContext.Response.Headers.RetryAfter = "60";
                return ValueTask.CompletedTask;
            };
        });
    }

    internal static void UseHttpSafety(this WebApplication app)
    {
        var policy = app.Services.GetRequiredService<RequestPolicy>();
        app.Use(async (context, next) =>
        {
            var start = Stopwatch.GetTimestamp();
            var request = context.Request;
            var response = context.Response;
            // Always own this identifier. A valid W3C traceparent separately links the caller's trace.
            context.TraceIdentifier = Guid.NewGuid().ToString("D");
            request.Headers.Remove(CorrelationHeader);
            response.OnStarting(() =>
            {
                response.Headers[CorrelationHeader] = context.TraceIdentifier;
                response.Headers.CacheControl = "no-store";
                return Task.CompletedTask;
            });

            try
            {
                if (!request.IsHttps)
                    await SafeProblems.Write(context, 400, "HttpsRequired");
                else if (!policy.Allows(request))
                    await SafeProblems.Write(context, 403, "OriginDenied");
                else if (request.ContentLength > policy.MaxBodyBytes)
                {
                    // Kestrel cannot drain an over-limit body for the next HTTP/1 request.
                    if (request.Protocol == "HTTP/1.1") response.Headers.Connection = "close";
                    await SafeProblems.Write(context, 413, "RequestTooLarge");
                }
                else
                    await next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                context.Abort();
            }
            catch (Exception exception)
            {
                if (response.HasStarted)
                {
                    context.Abort();
                    return;
                }
                response.Clear();
                if (IsStoreFailure(exception))
                {
                    await SafeProblems.Write(context, 503);
                    return;
                }
                int status = exception is BadHttpRequestException { StatusCode: 413 } ? 413 :
                    exception is BadHttpRequestException ? 400 : 500;
                await SafeProblems.Write(context, status);
            }
            finally
            {
                int status = context.RequestAborted.IsCancellationRequested ? 499 : response.StatusCode;
                app.Logger.Log(status >= 500 ? LogLevel.Error : LogLevel.Information,
                    "HTTP {Route} {Status} in {ElapsedMs} ms, correlation {CorrelationId}, trace {TraceId}",
                    Route(context), status, Stopwatch.GetElapsedTime(start).TotalMilliseconds,
                    context.TraceIdentifier, SafeProblems.Trace(context));
            }
        });

        app.UseRouting();
        app.UseCors();
        app.UseStatusCodePages(status =>
            SafeProblems.Write(status.HttpContext, status.HttpContext.Response.StatusCode));
        app.UseRateLimiter();
    }

    private static bool IsStoreFailure(Exception exception)
    {
        // A database provider can wrap a transport error. The innermost cause alone loses that context.
        for (Exception? cause = exception; cause != null; cause = cause.InnerException)
            if (cause is System.Data.Common.DbException or TimeoutException or
                CustomerServiceChat.Modules.Identity.SessionStoreUnavailableException)
                return true;
        return false;
    }

    private static string Route(HttpContext context) =>
        (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? "unmatched";

    private static int Limit(string? value, int fallback) => value is null ? fallback :
        int.TryParse(value, out var limit) && limit > 0 ? limit :
            throw new InvalidOperationException("Configure positive request limits.");

    private sealed record RequestPolicy(int MaxBodyBytes, string[] Origins)
    {
        public bool Allows(HttpRequest request)
        {
            var origin = request.Headers.Origin;
            if (origin.Count == 0) return true;
            if (origin.Count != 1) return false;
            if (origin[0] == "https://" + request.Host) return true;
            if (request.Path.StartsWithSegments("/api/v1")) return false;
            return Origins.Contains(origin[0], StringComparer.Ordinal) &&
                !request.Headers.ContainsKey("Cookie") && !request.Headers.ContainsKey("Authorization") &&
                !request.Headers.ContainsKey("Upgrade");
        }
    }
}
