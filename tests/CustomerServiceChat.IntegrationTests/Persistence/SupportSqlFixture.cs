using System.Runtime.InteropServices;
using System.Security.Cryptography;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Sql;
using CustomerServiceChat.Sql.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Testcontainers.MsSql;
using Xunit;

namespace CustomerServiceChat.IntegrationTests.Persistence;

[CollectionDefinition(nameof(SupportSqlFixture))]
public sealed class SupportCollection : ICollectionFixture<SupportSqlFixture>;

public sealed class SupportSqlFixture : IAsyncLifetime
{
    private const string Image = "mcr.microsoft.com/mssql/server:2022-CU28-GDR1-ubuntu-22.04";
    private const string ImageId = "sha256:99b1966006c4502b5646298f4950ad7f4793e91fa3f0d5d8b66f5a168cc27982";
    private readonly string host = "cs" + Guid.NewGuid().ToString("N")[..12];
    private MsSqlContainer? container;
    private string connection = "";

    public async Task InitializeAsync()
    {
        if (!OperatingSystem.IsLinux() || RuntimeInformation.OSArchitecture != Architecture.X64 ||
            !File.Exists("/var/run/docker.sock") || Environment.GetEnvironmentVariable("DOCKER_HOST") != null)
            throw new InvalidOperationException("Local Linux x64 Docker required.");

        container = new MsSqlBuilder(Image)
            .WithDockerEndpoint("unix:///var/run/docker.sock")
            .WithImagePullPolicy(image => image?.ID == ImageId ? false :
                throw new InvalidOperationException("Pre-pull the pinned SQL Server image."))
            .WithHostname(host)
            .WithPassword(Convert.ToHexString(RandomNumberGenerator.GetBytes(36)) + "Az1!")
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
            connection = await CreateDatabase();
            await using var db = Open();
            await db.Database.MigrateAsync(timeout.Token);
        }
        catch
        {
            await DisposeAsync();
            throw;
        }
    }

    // Never accept an externally supplied database, server or connection string.
    private async Task<string> CreateDatabase()
    {
        var port = container!.GetMappedPublicPort(1433);
        Assert.InRange(port, 1024, 65535);
        Assert.NotEqual(1433, port);
        var builder = new SqlConnectionStringBuilder(container.GetConnectionString())
        {
            DataSource = $"127.0.0.1,{port}", InitialCatalog = "master", Pooling = false, ConnectRetryCount = 0
        };
        await using var master = new SqlConnection(builder.ConnectionString);
        await master.OpenAsync();
        await using var command = master.CreateCommand();
        command.CommandText = "SELECT CONVERT(nvarchar(128), SERVERPROPERTY('MachineName'))";
        Assert.Equal(host, (string?)await command.ExecuteScalarAsync(), ignoreCase: true);
        builder.InitialCatalog = "CS_Test_" + Guid.NewGuid().ToString("N");
        command.CommandText = $"CREATE DATABASE [{builder.InitialCatalog}]";
        await command.ExecuteNonQueryAsync();
        return builder.ConnectionString;
    }

    private static SupportDbContext Context(string value)
    {
        var builder = new DbContextOptionsBuilder<SupportDbContext>();
        SupportDbContext.ConfigureSqlServer(builder, value);
        return new SupportDbContext(builder.Options);
    }

    internal string ConnectionString => connection;
    internal string Machine => host;

    internal SupportDbContext Open() => Context(connection);
    internal async Task<SupportDbContext> Blank() => Context(await CreateDatabase());

    internal static ApplicationUser User(BusinessRole role = BusinessRole.Customer)
    {
        var email = $"{Guid.NewGuid():N}@example.invalid";
        return new ApplicationUser
        {
            BusinessRole = role, AccountState = AccountState.Active, FirstName = "Test", LastName = "User",
            UserName = email, Email = email, NormalizedUserName = email.ToUpperInvariant(),
            NormalizedEmail = email.ToUpperInvariant(), CreatedAt = DateTime.UtcNow
        };
    }

    internal async Task<int> InsertUser(BusinessRole role = BusinessRole.Customer)
    {
        await using var db = Open();
        var user = User(role);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }

    internal async Task<int> Reject(object row, params int[] expected)
    {
        await using var db = Open();
        db.Add(row);
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        var number = Assert.IsType<SqlException>(error.InnerException).Number;
        Assert.Contains(number, expected);
        return number;
    }

    public async Task DisposeAsync()
    {
        if (container is null) return;
        await container.DisposeAsync();
        container = null;
    }
}
