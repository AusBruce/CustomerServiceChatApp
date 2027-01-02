using CustomerServiceChat.Sql;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Xunit;

namespace CustomerServiceChat.IntegrationTests.Persistence;

[Collection(nameof(SupportSqlFixture))]
public sealed class MigrationTests(SupportSqlFixture sql)
{
    [Fact]
    public async Task Apply_reverse_and_reapply_every_checkpoint_preserving_synthetic_legacy_data()
    {
        // This is a new, empty database inside this fixture's verified container.
        await using var db = await sql.Blank();
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE dbo.AspNetUsers (Id int PRIMARY KEY, UserName nvarchar(256) NOT NULL);
            INSERT dbo.AspNetUsers VALUES (1, N'sentinel');
            CREATE TABLE dbo.__EFMigrationsHistory (
                MigrationId nvarchar(150) PRIMARY KEY, ProductVersion nvarchar(32) NOT NULL);
            INSERT dbo.__EFMigrationsHistory VALUES (N'20250224073927_SqlInitial', N'8.0.4');
            """);
        var migrator = db.GetService<IMigrator>();
        var migrations = db.Database.GetMigrations().ToArray();
        string[][] steps =
        [
            ["AgentState", "ApplicationUser", "UserClaim", "UserLogin", "UserSession", "UserToken"],
            ["Conversation", "ConversationAssignment"],
            ["Message"]
        ];
        Assert.Equal(steps.Length, migrations.Length);
        foreach (var count in Enumerable.Range(1, steps.Length)
            .Concat(Enumerable.Range(0, steps.Length).Reverse())
            .Concat(Enumerable.Range(1, steps.Length)))
        {
            await migrator.MigrateAsync(count == 0 ? Migration.InitialDatabase : migrations[count - 1]);
            Assert.Equal(migrations.Take(count), await db.Database.GetAppliedMigrationsAsync());
            var tables = await db.Database.SqlQueryRaw<string>("""
                SELECT name AS [Value] FROM sys.tables
                WHERE schema_id = SCHEMA_ID('support') AND name <> '__EFMigrationsHistory'
                """).ToListAsync();
            Assert.Equal(steps.Take(count).SelectMany(s => s).Order(), tables.Order());
            Assert.Equal("sentinel", Assert.Single(await db.Database.SqlQueryRaw<string>(
                "SELECT UserName AS [Value] FROM dbo.AspNetUsers WHERE Id = 1").ToListAsync()));
            Assert.Equal("20250224073927_SqlInitial:8.0.4", Assert.Single(await db.Database.SqlQueryRaw<string>(
                "SELECT MigrationId + ':' + ProductVersion AS [Value] FROM dbo.__EFMigrationsHistory").ToListAsync()));
        }
        Assert.Empty(await db.Users.ToListAsync());
    }
}
