using System.Runtime.InteropServices;
using System.Security.Cryptography;
using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Testcontainers.MsSql;
using Xunit;

namespace API.Tests;

public sealed class SqlFixture : IAsyncLifetime
{
    private const string Image = "mcr.microsoft.com/mssql/server:2022-CU28-GDR1-ubuntu-22.04";
    private const string ImageId = "sha256:99b1966006c4502b5646298f4950ad7f4793e91fa3f0d5d8b66f5a168cc27982";
    private MsSqlContainer? container;
    private string connection = "";
    private readonly string key = RandomValue();
    internal readonly string Credential = RandomValue();
    internal static string RandomValue() => Convert.ToHexString(RandomNumberGenerator.GetBytes(36)) + "Az1!";

    public async Task InitializeAsync()
    {
        if (!OperatingSystem.IsLinux() || RuntimeInformation.OSArchitecture != Architecture.X64 ||
            !File.Exists("/var/run/docker.sock") || Environment.GetEnvironmentVariable("DOCKER_HOST") != null)
            throw new InvalidOperationException("Requires local native Linux x64 Docker. See docs/regression.md.");

        var id = "cs" + RandomValue()[..12].ToLowerInvariant();
        var secret = RandomValue();
        container = new MsSqlBuilder(Image)
            .WithDockerEndpoint("unix:///var/run/docker.sock")
            .WithImagePullPolicy(image => image?.ID == ImageId ? false :
                throw new InvalidOperationException("Pre-pull the pinned SQL Server image."))
            .WithHostname(id)
            .WithPassword(secret)
            .WithLogger(NullLogger.Instance)
            .WithCreateParameterModifier(p =>
            {
                var bindings = p.HostConfig?.PortBindings?["1433/tcp"];
                if (bindings == null || !bindings.Any())
                    throw new InvalidOperationException("Missing SQL port binding.");
                foreach (var binding in bindings)
                    binding.HostIP = "127.0.0.1";
            })
            .Build();
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));
            await container.StartAsync(timeout.Token);
            var port = container.GetMappedPublicPort(1433);
            var master = new SqlConnectionStringBuilder(container.GetConnectionString())
            {
                DataSource = $"127.0.0.1,{port}", InitialCatalog = "master", Pooling = false
            };
            // An available server without the required schema must refuse readiness.
            await Assert.ThrowsAsync<SqlException>(() => SchemaReadiness.CheckAsync(master.ConnectionString));
            var wrong = "cs" + RandomValue()[..12].ToLowerInvariant();
            var refusal = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                DisposableDatabase.CreateAsync(wrong, port, secret));
            Assert.Equal("Disposable database setup failed.", refusal.Message);
            connection = await DisposableDatabase.CreateAsync(id, port, secret);
            await using var host = Host();
            await using var scope = host.Services.CreateAsyncScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            Assert.False(await users.Users.AnyAsync());
            foreach (var name in new[] { "alice", "bob", "carol" })
            {
                var result = await users.CreateAsync(new AppUser
                {
                    UserName = name, KnownAs = name, City = "", Country = "", Gender = "",
                    DateOfBirth = new DateOnly(1990, 1, 1)
                }, Credential);
                Assert.True(result.Succeeded);
            }
        }
        catch
        {
            await DisposeAsync();
            throw;
        }
    }

    internal DataContext Database(Action? countCommand = null)
    {
        var options = new DbContextOptionsBuilder<DataContext>().UseSqlServer(connection);
        if (countCommand != null)
            options.LogTo(_ => countCommand(), [RelationalEventId.CommandExecuted]);
        return new DataContext(options.Options);
    }
    internal WebApplicationFactory<Program> Host() => new TestHost(connection, key);

    public async Task DisposeAsync()
    {
        if (container is null) return;
        await container.DisposeAsync();
        container = null;
    }

    private sealed class TestHost(string sql, string signing) : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            // Supply host settings before minimal hosting performs startup validation.
            builder.ConfigureHostConfiguration(c => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = sql, ["TokenKey"] = signing,
                ["DevelopmentSeed:Enabled"] = "false", [HostDefaults.EnvironmentKey] = "Testing"
            }));
            builder.ConfigureLogging(log => log.ClearProviders());
            return base.CreateHost(builder);
        }
    }
}
