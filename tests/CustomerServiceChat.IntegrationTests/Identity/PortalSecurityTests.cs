using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Xml.Linq;
using CustomerServiceChat.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using Xunit;

namespace CustomerServiceChat.IntegrationTests.Identity;

internal sealed class PortalClock : TimeProvider
{
    internal DateTimeOffset Now { get; set; } = DateTimeOffset.FromUnixTimeSeconds(1_900_000_000);
    public override DateTimeOffset GetUtcNow() => Now;
}

internal sealed class PortalHost(PortalKeys? keys, PortalClock clock, string? connection = null,
    string environment = "Production", Action<IServiceCollection>? configure = null) : WebApplicationFactory<Program>
{
    internal const string PublicOrigin = "https://public.example.invalid";
    internal readonly Capture Logs = new();

    protected override void ConfigureWebHost(IWebHostBuilder host)
    {
        host.UseEnvironment(environment);
        host.UseSetting("HttpSafety:AllowedOrigins:0", PublicOrigin);
        host.UseSetting("ConnectionStrings:Support", connection ?? "");
        keys?.Configure(host);
        host.ConfigureServices(services =>
        {
            services.AddSingleton<TimeProvider>(clock);
            configure?.Invoke(services);
        });
        host.ConfigureLogging(logging =>
            logging.ClearProviders().SetMinimumLevel(LogLevel.Trace).AddProvider(Logs));
    }

    internal sealed class Capture : ILoggerProvider, ILogger
    {
        internal readonly ConcurrentQueue<string> Entries = new();
        public ILogger CreateLogger(string categoryName) => this;
        public bool IsEnabled(LogLevel level) => true;
        public void Dispose() { }
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error,
            Func<TState, Exception?, string> format) => Entries.Enqueue(format(state, error) + error);
    }
}

internal sealed class PortalBrowser(PortalHost host) : IDisposable
{
    internal const string Secret = "__Host-PortalAntiforgery";
    internal const string Token = "XSRF-TOKEN";
    internal const string Auth = "__Host-Portal";
    internal const string Origin = "https://localhost";
    internal readonly Dictionary<string, string> Cookies = new();
    private readonly HttpClient client = host.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri(Origin + "/api/v1/auth/"), HandleCookies = false, AllowAutoRedirect = false
    });

    public void Dispose() => client.Dispose();

    internal async Task<HttpResponseMessage> Send(string path, HttpStatusCode expected,
        object? body = null, string? origin = Origin, string? token = null)
    {
        using var request = new HttpRequestMessage(body == null ? HttpMethod.Get : HttpMethod.Post, path);
        if (origin != null) request.Headers.Add("Origin", origin);
        if (Cookies.Count > 0)
            request.Headers.Add("Cookie", string.Join("; ", Cookies.Select(pair => pair.Key + "=" + pair.Value)));
        if (body != null)
        {
            request.Content = JsonContent.Create(body);
            token ??= Cookies.GetValueOrDefault(Token);
            if (!string.IsNullOrEmpty(token)) request.Headers.Add("X-XSRF-TOKEN", token);
        }
        var response = await client.SendAsync(request);
        Assert.Equal(expected, response.StatusCode);
        Assert.Null(response.Headers.Location);
        Assert.True(response.Headers.CacheControl?.NoStore);
        if ((int)expected >= 400)
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        foreach (var cookie in SetCookies(response))
        {
            if (cookie.MaxAge == TimeSpan.Zero || cookie.Expires <= DateTimeOffset.UnixEpoch ||
                cookie.Value.Length == 0) Cookies.Remove(cookie.Name.ToString());
            else Cookies[cookie.Name.ToString()] = cookie.Value.ToString();
        }
        return response;
    }

    internal static IList<SetCookieHeaderValue> SetCookies(HttpResponseMessage response) =>
        response.Headers.TryGetValues("Set-Cookie", out var values)
            ? SetCookieHeaderValue.ParseList(values.ToList()) : [];

    internal Task<HttpResponseMessage> Bootstrap() => Send("antiforgery", HttpStatusCode.NoContent);
}

public sealed class PortalSecurityTests
{
    [Fact]
    public async Task MissingKeyConfigurationCannotIssueCookiesOrReachProtectedActions()
    {
        using var host = new PortalHost(null, new PortalClock());
        using var browser = new PortalBrowser(host);
        using var token = await browser.Send("antiforgery", HttpStatusCode.ServiceUnavailable);
        using var session = await browser.Send("session", HttpStatusCode.ServiceUnavailable);
        Assert.Empty(browser.Cookies);
    }

    [Fact]
    public async Task BootstrapIssuesProtectedSecretAndReadableRequestTokenWithEncryptedKeys()
    {
        using var keys = new PortalKeys();
        using var host = new PortalHost(keys, new PortalClock());
        using var browser = new PortalBrowser(host);
        using var response = await browser.Bootstrap();
        var cookies = PortalBrowser.SetCookies(response);
        Assert.Equal(2, cookies.Count);
        Assert.All(cookies, cookie =>
        {
            Assert.True(cookie.Secure);
            Assert.False(cookie.Domain.HasValue);
            Assert.Equal("/", cookie.Path.ToString());
            Assert.Equal(Microsoft.Net.Http.Headers.SameSiteMode.Strict, cookie.SameSite);
        });
        Assert.True(cookies.Single(c => c.Name == PortalBrowser.Secret).HttpOnly);
        Assert.False(cookies.Single(c => c.Name == PortalBrowser.Token).HttpOnly);
        var key = XDocument.Load(Assert.Single(Directory.EnumerateFiles(keys.Ring, "key-*.xml")));
        var names = key.Descendants().Select(e => e.Name.LocalName).ToArray();
        Assert.Contains("encryptedSecret", names);
        Assert.DoesNotContain("masterKey", names);
    }

    [Fact]
    public async Task VersionedCredentialsCannotUsePublicCorsEvenForBootstrapOrSession()
    {
        using var keys = new PortalKeys();
        using var host = new PortalHost(keys, new PortalClock());
        using var browser = new PortalBrowser(host);
        foreach (var path in new[] { "antiforgery", "session" })
        {
            using var result = await browser.Send(path, HttpStatusCode.Forbidden, origin: PortalHost.PublicOrigin);
            Assert.False(result.Headers.Contains("Access-Control-Allow-Origin"));
        }
        Assert.Empty(browser.Cookies);
    }

    [Fact]
    public async Task MissingInvalidForeignAndCrossEnvironmentTokensFailBeforeDatabaseAccess()
    {
        using var keys = new PortalKeys();
        var clock = new PortalClock();
        using var host = new PortalHost(keys, clock);
        using var browser = new PortalBrowser(host);
        using var other = new PortalBrowser(host);
        var input = new { email = "synthetic@example.invalid", password = Guid.NewGuid().ToString() };
        using var absent = await browser.Send("login/customer", HttpStatusCode.Forbidden, input);
        using var bootstrap = await browser.Bootstrap();
        using var second = await other.Bootstrap();
        foreach (var path in new[] { "login/customer", "login/staff", "register" })
        {
            using var empty = await browser.Send(path, HttpStatusCode.Forbidden, input, token: "");
            using var invalid = await browser.Send(path, HttpStatusCode.Forbidden, input, token: "invalid");
            using var foreign = await browser.Send(path, HttpStatusCode.Forbidden, input,
                token: other.Cookies[PortalBrowser.Token]);
            using var origin = await browser.Send(path, HttpStatusCode.Forbidden, input, origin: null);
        }
        using var dev = new PortalHost(keys, clock, environment: "Development");
        using var isolated = new PortalBrowser(dev);
        foreach (var pair in browser.Cookies) isolated.Cookies.Add(pair.Key, pair.Value);
        using var rejected = await isolated.Send("login/customer", HttpStatusCode.Forbidden, input);
        using var unavailable = await browser.Send("login/customer", HttpStatusCode.ServiceUnavailable, input);
        using var denied = await browser.Send("session", HttpStatusCode.Unauthorized);
        Assert.DoesNotContain(host.Logs.Entries, entry => entry.Contains(input.password) ||
            entry.Contains(input.email) || browser.Cookies.Values.Any(entry.Contains));
    }
}
