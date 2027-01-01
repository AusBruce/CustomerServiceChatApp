using System.Security.Cryptography;
using System.Text.RegularExpressions;
using API.Entities;
using API.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public static class DisposableDatabase
{
    // No server, database or connection string is accepted from configuration.
    // The Docker hostname is a fresh capability checked on the open SQL session.
    public static async Task<string> CreateAsync(string id, int port, string password, string? appPassword = null)
    {
        try
        {
            appPassword ??= Convert.ToHexString(RandomNumberGenerator.GetBytes(32)) + "Az2!";
            if (!Regex.IsMatch(id, @"\Acs[a-f0-9]{12}\z") || port is < 1024 or > 65535 or 1433
                || password.Length < 16 || password == appPassword || appPassword.Length is < 16 or > 128)
                throw new InvalidOperationException();

            var sql = new SqlConnectionStringBuilder
            {
                DataSource = $"127.0.0.1,{port}", InitialCatalog = "master", UserID = "sa",
                Password = password, Encrypt = true, TrustServerCertificate = true,
                Pooling = false, ConnectTimeout = 10, ConnectRetryCount = 0
            };
            await using var connection = new SqlConnection(sql.ConnectionString);
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT CONVERT(nvarchar(128), SERVERPROPERTY('MachineName'))";
            if (!string.Equals(await command.ExecuteScalarAsync() as string, id, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException();

            // CREATE only. An existing database (even a partial previous run) fails here.
            var database = "CS_Test_" + id;
            command.CommandText = $"CREATE DATABASE [{database}]";
            await command.ExecuteNonQueryAsync();
            command.CommandText = """
                DECLARE @statement nvarchar(512) =
                    N'CREATE LOGIN [cs_app] WITH PASSWORD = '
                    + QUOTENAME(@value, '''');
                EXEC(@statement);
                """;
            command.Parameters.AddWithValue("@value", appPassword);
            await command.ExecuteNonQueryAsync();
            command.Parameters.Clear();
            await connection.ChangeDatabaseAsync(database);
            var options = new DbContextOptionsBuilder<DataContext>().UseSqlServer(connection).Options;
            await using var db = new DataContext(options);
            await db.Database.MigrateAsync();
            command.CommandText = """
                CREATE USER [cs_app] FOR LOGIN [cs_app];
                ALTER ROLE db_datareader ADD MEMBER [cs_app];
                ALTER ROLE db_datawriter ADD MEMBER [cs_app];
                """;
            await command.ExecuteNonQueryAsync();

            sql.InitialCatalog = database;
            sql.UserID = "cs_app";
            sql.Password = appPassword;
            sql.Pooling = true;
            await SchemaReadiness.CheckAsync(sql.ConnectionString);
            return sql.ConnectionString;
        }
        catch (Exception)
        {
            // Never retain provider diagnostics, including the SQL command text.
            throw new InvalidOperationException("Disposable database setup failed.");
        }
    }

    public static async Task<int> SetupAsync()
    {
        // The CLI accepts only a fresh fixture descriptor over private stdin.
        if (Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") != "Development")
            return 1;

        string? connection = null;
        var input = new ConfigurationBuilder().AddJsonStream(Console.OpenStandardInput()).Build();
        return await StartupGate.RunAsync(async () =>
        {
            connection = await CreateAsync(input["marker"]!, int.Parse(input["port"]!), input["sa"]!, input["app"]!);
        }, StartupSettings.SeedSettings(input, true), async seed =>
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddDbContext<DataContext>(options => options.UseSqlServer(connection));
            services.AddIdentityServices(input);
            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            await Seed.SeedUsers(scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>(),
                scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>(), seed);
        }, () => { }, Console.Error.WriteLine);
    }
}
