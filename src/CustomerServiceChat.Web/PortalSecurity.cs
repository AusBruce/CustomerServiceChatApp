using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.DataProtection;

namespace CustomerServiceChat.Web;

internal static class PortalSecurity
{
    internal const string SecretCookie = "__Host-PortalAntiforgery";
    internal const string RequestCookie = "XSRF-TOKEN";
    private const string Header = "X-XSRF-TOKEN";

    private sealed record KeyRing(X509Certificate2 Certificate) : IDisposable
    {
        public void Dispose() => Certificate.Dispose();
    }

    internal static void AddPortalSecurity(this WebApplicationBuilder builder)
    {
        // Provider exceptions and diagnostics may contain identifiers, submitted fields or key paths.
        // CS-027 records a safe completion event with status and correlation for each request.
        foreach (var category in new[] { "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore.DataProtection",
            "Microsoft.AspNetCore.Authentication", "Microsoft.AspNetCore.Antiforgery", "Microsoft.AspNetCore.Identity" })
            builder.Logging.AddFilter(category, LogLevel.None);

        var settings = builder.Configuration.GetSection("PortalKeys");
        if (!settings.Exists()) return; // Empty target host. No fallback authentication or default key storage.
        var directory = settings["Directory"];
        var file = settings["Certificate"];
        var password = settings["Password"];
        if (!Path.IsPathFullyQualified(directory ?? "") || !Directory.Exists(directory) ||
            !Path.IsPathFullyQualified(file ?? "") || !File.Exists(file) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Configure private portal key storage and a protected certificate.");

        X509Certificate2 certificate;
        try
        {
            // macOS requires a temporary keychain for PFX import. Do not persist the key or install trust.
            var import = OperatingSystem.IsMacOS() ? X509KeyStorageFlags.DefaultKeySet : X509KeyStorageFlags.EphemeralKeySet;
            certificate = X509CertificateLoader.LoadPkcs12FromFile(file, password, import);
            using var rsa = certificate.GetRSAPrivateKey();
            if (rsa == null || rsa.KeySize < 2048) throw new CryptographicException();
        }
        catch (Exception error) when (error is CryptographicException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Cannot load the portal key protection certificate.");
        }
        builder.Services.AddSingleton(_ => new KeyRing(certificate));
        builder.Services.AddPortalAuthentication();
        builder.Services.AddDataProtection()
            .SetApplicationName("CustomerServiceChat.Portal." + builder.Environment.EnvironmentName)
            .PersistKeysToFileSystem(new DirectoryInfo(directory))
            .ProtectKeysWithCertificate(certificate)
            .UnprotectKeysWithAnyCertificate(certificate);
        builder.Services.AddAntiforgery(options =>
        {
            options.HeaderName = Header;
            options.SuppressReadingTokenFromFormBody = true;
            options.Cookie.Name = SecretCookie;
            options.Cookie.Path = "/";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });
    }

    internal static void UsePortalSecurity(this WebApplication app)
    {
        bool configured = app.Services.GetService<KeyRing>() != null;
        if (configured)
        {
            app.UseAuthentication();
            app.UseAuthorization();
        }
        app.Use(async (context, next) =>
        {
            var request = context.Request;
            if (!request.Path.StartsWithSegments("/api/v1"))
            {
                await next(context);
                return;
            }
            if (!configured)
            {
                await SafeProblems.Write(context, 503);
                return;
            }
            if (!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method) &&
                !HttpMethods.IsOptions(request.Method))
            {
                if (request.Headers.Origin.Count != 1 || request.Headers.Origin[0] != "https://" + request.Host ||
                    request.Headers[Header].Count != 1 ||
                    !await context.RequestServices.GetRequiredService<IAntiforgery>().IsRequestValidAsync(context))
                {
                    await SafeProblems.Write(context, 403);
                    return;
                }
            }
            await next(context);
        });

        if (configured)
            app.MapGet("/api/v1/auth/antiforgery", (HttpContext context) =>
            {
                Refresh(context);
                return Results.NoContent();
            });
    }

    internal static void Refresh(HttpContext context)
    {
        var tokens = context.RequestServices.GetRequiredService<IAntiforgery>().GetAndStoreTokens(context);
        context.Response.Cookies.Append(RequestCookie, tokens.RequestToken!,
            new CookieOptions { Secure = true, HttpOnly = false, Path = "/", SameSite = SameSiteMode.Strict });
    }
}
