using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using System.Text.Json;
using CustomerServiceChat.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace CustomerServiceChat.IntegrationTests;

// The test assembly is added to MVC only by this fixture, never by the target process.
[ApiController]
[Route("_probe")]
public sealed class ProbeController : ControllerBase
{
    public const string Marker = "fixture-private-content";

    public record Form([Required(ErrorMessage = Marker)] string? Text);

    [HttpPost("form")]
    public IActionResult Validate(Form input) => NoContent();

    [HttpGet("fail/{id}")]
    public IActionResult Fail(string id)
    {
        Response.Headers["X-Unsafe"] = Marker;
        throw new InvalidOperationException(Marker);
    }

    [HttpGet("ok/{id}")]
    public IActionResult Success(string id) => NoContent();

    [HttpGet("denied")]
    public IActionResult Denied() => Unauthorized();
}

public class HttpSafetyTests
{
    private const string Origin = "https://approved.example";
    private const string Marker = ProbeController.Marker;
    private const string Header = "X-Correlation-ID";
    private readonly Capture logs = new();

    private sealed class Capture : ILoggerProvider, ILogger
    {
        public readonly ConcurrentQueue<string> Entries = new();
        public ILogger CreateLogger(string categoryName) => this;
        public bool IsEnabled(LogLevel level) => true;
        public void Dispose() { }
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error,
            Func<TState, Exception?, string> format) => Entries.Enqueue(format(state, error) + error);
    }

    private WebApplicationFactory<Program> Host(string? origin = Origin, string environment = "Production",
        bool probes = true, int permits = 120) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            if (origin != null) builder.UseSetting("HttpSafety:AllowedOrigins:0", origin);
            builder.UseSetting("HttpSafety:RequestsPerMinute", permits.ToString());
            builder.UseSetting("HttpSafety:MaxBodyBytes", "1024");
            builder.ConfigureLogging(logging =>
                logging.ClearProviders().SetMinimumLevel(LogLevel.Trace).AddProvider(logs));
            if (probes)
                builder.ConfigureServices(services =>
                    services.AddControllers().AddApplicationPart(typeof(ProbeController).Assembly));
        });

    private static HttpClient Client(WebApplicationFactory<Program> host) =>
        host.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

    private static async Task<JsonElement> Problem(HttpResponseMessage response, int status, string code)
    {
        Assert.Equal(status, (int)response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var correlation = Assert.Single(response.Headers.GetValues(Header));
        Assert.True(Guid.TryParseExact(correlation, "D", out _));
        var text = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(Marker, text + response.Headers + response.Content.Headers);
        var body = JsonSerializer.Deserialize<JsonElement>(text);
        Assert.Equal(status, body.GetProperty("status").GetInt32());
        Assert.Equal("urn:customer-service:problem:" + code, body.GetProperty("type").GetString());
        Assert.Equal(code, body.GetProperty("code").GetString());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("title").GetString()));
        Assert.False(string.IsNullOrEmpty(body.GetProperty("detail").GetString()));
        Assert.False(string.IsNullOrEmpty(body.GetProperty("traceId").GetString()));
        Assert.Equal("urn:uuid:" + correlation, body.GetProperty("instance").GetString());
        Assert.Equal(correlation, body.GetProperty("correlationId").GetString());
        return body;
    }

    [Fact]
    public async Task RejectsPlaintextAndIgnoresUntrustedForwarding()
    {
        using var host = Host();
        using var client = Client(host);
        client.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");
        using var response = await client.GetAsync("http://localhost/_probe/ok/1");
        await Problem(response, 400, "HttpsRequired");
        Assert.Null(response.Headers.Location);
    }

    [Fact]
    public async Task AllowsOnlyExplicitPublicOriginAndPreflight()
    {
        using var host = Host();
        using var client = Client(host);
        client.DefaultRequestHeaders.Add("Origin", Origin);
        using var preflight = new HttpRequestMessage(HttpMethod.Options, "_probe/form");
        preflight.Headers.Add("Access-Control-Request-Method", "POST");
        preflight.Headers.Add("Access-Control-Request-Headers", "Content-Type");
        using var result = await client.SendAsync(preflight);
        Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);
        Assert.Equal(Origin, Assert.Single(result.Headers.GetValues("Access-Control-Allow-Origin")));
        Assert.Contains("POST", result.Headers.GetValues("Access-Control-Allow-Methods").SelectMany(s => s.Split(',')));
        Assert.DoesNotContain("Access-Control-Allow-Credentials", result.Headers.Select(h => h.Key));
        using var ok = await client.PostAsJsonAsync("_probe/form", new { text = "synthetic" });
        Assert.Equal(HttpStatusCode.NoContent, ok.StatusCode);
        Assert.Equal(Origin, Assert.Single(ok.Headers.GetValues("Access-Control-Allow-Origin")));
        Assert.False(ok.Headers.Contains("Access-Control-Allow-Credentials"));
    }

    [Theory]
    [InlineData("https://approved.example.invalid", false)]
    [InlineData("https://approved.example.invalid", true)]
    [InlineData("null", false)]
    [InlineData("http://approved.example", false)]
    public async Task RejectsUnapprovedOriginsBeforeDispatch(string origin, bool preflight)
    {
        using var host = Host();
        using var client = Client(host);
        using var request = new HttpRequestMessage(preflight ? HttpMethod.Options : HttpMethod.Get, "_probe/ok/1");
        request.Headers.Add("Origin", origin);
        if (preflight) request.Headers.Add("Access-Control-Request-Method", "GET");
        using var result = await client.SendAsync(request);
        await Problem(result, 403, "OriginDenied");
        Assert.False(result.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task RejectsCrossOriginCredentialsAndAllowsSameOrigin()
    {
        using var host = Host();
        using var client = Client(host);
        client.DefaultRequestHeaders.Add("Cookie", "example=" + Marker);
        client.DefaultRequestHeaders.Add("Origin", Origin);
        using var denied = await client.GetAsync("_probe/ok/1");
        await Problem(denied, 403, "OriginDenied");
        client.DefaultRequestHeaders.Remove("Origin");
        client.DefaultRequestHeaders.Add("Origin", "https://localhost");
        using var ok = await client.GetAsync("_probe/ok/1");
        Assert.Equal(HttpStatusCode.NoContent, ok.StatusCode);
    }

    [Fact]
    public async Task CrossOriginIsDisabledByDefault()
    {
        using var host = Host(origin: null);
        using var client = Client(host);
        client.DefaultRequestHeaders.Add("Origin", Origin);
        using var result = await client.GetAsync("_probe/ok/1");
        await Problem(result, 403, "OriginDenied");
        Assert.False(result.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RejectsUnsafeLimits(int permits)
    {
        using var host = Host(permits: permits);
        Assert.Throws<InvalidOperationException>(() => Client(host));
    }

    [Theory]
    [InlineData("https://*.example")]
    [InlineData("http://approved.example")]
    [InlineData("https://approved.example/path")]
    public void RejectsUnsafeConfiguration(string origin)
    {
        using var host = Host(origin);
        Assert.Throws<InvalidOperationException>(() => Client(host));
    }

    [Fact]
    public async Task ValidationNeverUsesSubmittedKeysValuesOrValidatorMessages()
    {
        using var host = Host();
        using var client = Client(host);
        using var invalid = await client.PostAsJsonAsync("_probe/form", new { text = " " });
        var result = await Problem(invalid, 400, "ValidationFailed");
        var field = Assert.Single(result.GetProperty("errors").EnumerateObject());
        Assert.Equal("text", field.Name);
        using var malformed = await client.PostAsync("_probe/form",
            new StringContent("{\"" + Marker + "\":", Encoding.UTF8, "application/json"));
        var fallback = await Problem(malformed, 400, "ValidationFailed");
        Assert.Equal("request", Assert.Single(fallback.GetProperty("errors").EnumerateObject()).Name);
        Assert.DoesNotContain(logs.Entries, entry => entry.Contains(Marker));
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public async Task RedactsExceptionsRequestsAndHeadersWhileCorrelatingLogs(string environment)
    {
        using var host = Host(environment: environment);
        using var client = Client(host);
        client.DefaultRequestHeaders.Add("Cookie", "example=" + Marker);
        client.DefaultRequestHeaders.Add(Header, Marker);
        using var failed = await client.GetAsync("_probe/fail/" + Marker + "?query=" + Marker);
        var problem = await Problem(failed, 500, "UnexpectedFailure");
        Assert.DoesNotContain("Exception", problem.GetRawText());
        var id = problem.GetProperty("correlationId").GetString()!;
        Assert.Contains(logs.Entries, entry => entry.Contains(id) && entry.Contains("500"));
        Assert.DoesNotContain(logs.Entries, entry => entry.Contains(Marker));
    }

    [Fact]
    public async Task ServerOwnsCorrelationAndApiDenialsAreNotRedirects()
    {
        using var host = Host();
        using var client = Client(host);
        string supplied = Guid.NewGuid().ToString("D");
        client.DefaultRequestHeaders.Add(Header, supplied);
        using var first = await client.GetAsync("_probe/ok/1");
        var id = Assert.Single(first.Headers.GetValues(Header));
        Assert.NotEqual(supplied, id);
        using var second = await client.GetAsync("_probe/denied");
        await Problem(second, 401, "AuthenticationRequired");
        Assert.Null(second.Headers.Location);
        Assert.NotEqual(id, Assert.Single(second.Headers.GetValues(Header)));
        Assert.DoesNotContain(logs.Entries, entry => entry.Contains(supplied));
    }

    [Fact]
    public async Task PropagatesW3CTraceSeparatelyFromTheServerCorrelationId()
    {
        using var host = Host();
        using var client = Client(host);
        var trace = Guid.NewGuid().ToString("N");
        client.DefaultRequestHeaders.Add("traceparent", $"00-{trace}-0000000000001234-01");
        using var result = await client.GetAsync("_probe/denied");
        var problem = await Problem(result, 401, "AuthenticationRequired");
        Assert.Equal(trace, problem.GetProperty("traceId").GetString());
        var id = Assert.Single(result.Headers.GetValues(Header));
        Assert.Contains(logs.Entries, e => e.Contains(id) && e.Contains(trace));
    }

    [Fact]
    public async Task RejectsKnownAndChunkedOversizeBodiesAtTheRealTransport()
    {
        // TestServer does not implement Kestrel's incremental body limit.
        using var key = ECDsa.Create();
        var request = new CertificateRequest("CN=localhost", key, HashAlgorithmName.SHA256);
        var now = DateTimeOffset.UtcNow;
        using var certificate = request.CreateSelfSigned(now.AddMinutes(-1), now.AddMinutes(5));
        using var host = Host();
        host.UseKestrel(options => options.Listen(IPAddress.Loopback, 0, listen => listen.UseHttps(certificate)));
        host.StartServer();
        var addresses = host.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!;
        var endpoint = new Uri(Assert.Single(addresses.Addresses));
        Assert.True(endpoint.IsLoopback);
        using var client = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            ServerCertificateCustomValidationCallback = (_, peer, _, _) => certificate.Equals(peer)
        }) { BaseAddress = endpoint };
        var payload = new { text = new string('a', 1024) };
        using var ok = await client.PostAsJsonAsync("_probe/form", new { text = "valid" });
        Assert.Equal(HttpStatusCode.NoContent, ok.StatusCode);
        using var known = await client.PostAsync("_probe/form",
            new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));
        await Problem(known, 413, "RequestTooLarge");
        using var chunked = await client.PostAsJsonAsync("_probe/form", payload);
        await Problem(chunked, 413, "RequestTooLarge");
    }

    [Fact]
    public async Task LimitsByRouteTemplateAndPeerRatherThanInputOrForwardedHeaders()
    {
        using var host = Host(permits: 2);
        using var client = Client(host);
        for (int n = 1; n <= 3; n++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "_probe/ok/" + n);
            request.Headers.Add("X-Forwarded-For", "192.0.2." + n);
            using var response = await client.SendAsync(request);
            if (n <= 2)
                Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            else
            {
                await Problem(response, 429, "RateLimited");
                Assert.Equal(TimeSpan.FromMinutes(1), response.Headers.RetryAfter?.Delta);
            }
        }
        using var other = await client.GetAsync("_probe/denied");
        await Problem(other, 401, "AuthenticationRequired");
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public async Task NormalHostHasNoProbeOrLegacyHandlers(string environment)
    {
        using var host = Host(null, environment, probes: false);
        using var client = Client(host);
        foreach (string path in new[] { "_probe/ok/1", "_probe/fail/1", "api/buggy/server-error", "weatherforecast" })
        {
            using var response = await client.GetAsync(path);
            await Problem(response, 404, "NotFound");
        }
    }
}
