using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using CustomerServiceChat.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CustomerServiceChat.IntegrationTests.Identity;

internal static class RegistrationBrowser
{
    internal const string Register = "/api/v1/auth/register";

    internal static Dictionary<string, string> Fields(string email)
    {
        var passphrase = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        return new()
        {
            ["firstName"] = "  Example ", ["lastName"] = "Resident", ["email"] = email,
            ["password"] = passphrase, ["confirmation"] = passphrase
        };
    }

    internal static async Task<HttpClient> Client(WebApplicationFactory<Program> host)
    {
        var client = host.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false
        });
        client.DefaultRequestHeaders.Add("Origin", "https://localhost");
        using var bootstrap = await client.GetAsync("/api/v1/auth/antiforgery");
        Assert.Equal(HttpStatusCode.NoContent, bootstrap.StatusCode);
        var cookie = bootstrap.Headers.GetValues("Set-Cookie").Single(v => v.StartsWith("XSRF-TOKEN="));
        client.DefaultRequestHeaders.Add("X-XSRF-TOKEN", Uri.UnescapeDataString(cookie.Split(';')[0].Split('=', 2)[1]));
        return client;
    }
}

public sealed class RegistrationBoundaryTests
{
    [Fact]
    public async Task Invalid_fields_password_mismatch_and_role_injection_are_account_independent()
    {
        using var keys = new PortalKeys();
        using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(keys.Configure);
        using var client = await RegistrationBrowser.Client(host);
        // Deliberately no connection. Every failure must precede any attempt to query the account.
        foreach (var (key, value) in new[]
        {
            ("firstName", " "), ("lastName", new string('x', 257)), ("email", "invalid-private-marker"),
            ("password", new string('p', 14)), ("confirmation", Guid.NewGuid().ToString("N")),
            ("role", "Admin"), ("businessRole", "Agent"), ("accountState", "Active")
        })
        {
            var fields = RegistrationBrowser.Fields("private-marker@example.invalid");
            fields[key] = value;
            if (key == "password") fields["confirmation"] = value;
            using var response = await client.PostAsJsonAsync(RegistrationBrowser.Register, fields);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
            Assert.False(response.Headers.Contains("Set-Cookie"));
            var text = await response.Content.ReadAsStringAsync();
            var body = JsonSerializer.Deserialize<JsonElement>(text);
            Assert.Equal("ValidationFailed", body.GetProperty("code").GetString());
            Assert.False(text.Contains("private-marker") || text.Contains(fields["password"]));
            Assert.True(body.GetProperty("errors").EnumerateObject().Any());
        }
    }

    [Fact]
    public async Task Registration_requires_the_same_origin_and_valid_request_token()
    {
        using var keys = new PortalKeys();
        using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(keys.Configure);
        using var client = await RegistrationBrowser.Client(host);
        var fields = RegistrationBrowser.Fields("synthetic@example.invalid");
        foreach (var header in new[] { "Origin", "X-XSRF-TOKEN" })
        {
            var saved = client.DefaultRequestHeaders.GetValues(header).Single();
            client.DefaultRequestHeaders.Remove(header);
            using var missing = await client.PostAsJsonAsync(RegistrationBrowser.Register, fields);
            Assert.Equal(HttpStatusCode.Forbidden, missing.StatusCode);
            client.DefaultRequestHeaders.Add(header, header == "Origin" ? "https://else.example" : "invalid");
            using var invalid = await client.PostAsJsonAsync(RegistrationBrowser.Register, fields);
            Assert.Equal(HttpStatusCode.Forbidden, invalid.StatusCode);
            client.DefaultRequestHeaders.Remove(header);
            client.DefaultRequestHeaders.Add(header, saved);
        }
    }
}
