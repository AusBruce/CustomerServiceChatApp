using System.Net;
using CustomerServiceChat.Sql;
using CustomerServiceChat.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CustomerServiceChat.IntegrationTests;

public class HostTests
{
    private static WebApplicationFactory<Program> Host(string? support = null) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            host.UseEnvironment("Production");
            host.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = "legacy-sentinel",
                    ["ConnectionStrings:Support"] = support
                }));
        });

    [Fact]
    public void TargetServicesResolveWithIsolatedScopesAndNoDatabaseAccess()
    {
        using var host = Host("support-sentinel");
        using var first = host.Services.CreateScope();
        using var second = host.Services.CreateScope();
        Assert.Same(TimeProvider.System, first.ServiceProvider.GetRequiredService<TimeProvider>());
        var options = first.ServiceProvider.GetRequiredService<SupportDatabaseOptions>();
        Assert.Equal("support-sentinel", options.ConnectionString);
        Assert.Same(options, first.ServiceProvider.GetRequiredService<SupportDatabaseOptions>());
        Assert.NotSame(options, second.ServiceProvider.GetRequiredService<SupportDatabaseOptions>());
    }

    [Fact]
    public async Task EmptyHostCannotFallBackToLegacyDatabaseOrRoutes()
    {
        using var host = Host();
        using var scope = host.Services.CreateScope();
        Assert.Null(scope.ServiceProvider.GetRequiredService<SupportDatabaseOptions>().ConnectionString);
        using var client = host.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        foreach (var path in new[] { "/", "/weatherforecast", "/api/buggy/server-error", "/api/users",
                                    "/api/account/login", "/hubs/message/negotiate", "/hubs/presence/negotiate" })
        {
            using var response = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
