using System.Security.Cryptography;
using System.Text.Json;
using CustomerServiceChat.IntegrationTests.Persistence;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Sql;
using CustomerServiceChat.Sql.Identity;
using CustomerServiceChat.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CustomerServiceChat.IntegrationTests.Identity;

[Collection(nameof(SupportSqlFixture))]
public sealed class IdentityProvisioningTests(SupportSqlFixture sql)
{
    private static LocalStaff Staff(string? email = null) => new()
    {
        Email = email ?? $"{Guid.NewGuid():N}@example.invalid",
        Password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24))
    };

    private async Task<SupportDbContext> Fresh()
    {
        var db = await sql.Blank();
        await db.Database.MigrateAsync();
        return db;
    }

    private async Task<int> Run(SupportDbContext db, LocalStaff admin, LocalStaff[] agents, string? machine = null)
    {
        var cs = new SqlConnectionStringBuilder(sql.ConnectionString);
        var settings = new StaffBootstrap
        {
            DatabaseUser = cs.UserID, DatabasePassword = cs.Password,
            Machine = machine ?? sql.Machine, Database = db.Database.GetDbConnection().Database,
            Port = int.Parse(cs.DataSource.Split(',')[1]),
            Admin = admin, Agents = agents
        };
        using var input = new MemoryStream(JsonSerializer.SerializeToUtf8Bytes(settings));
        return await BootstrapCommand.RunAsync(input, true);
    }

    [Fact]
    public async Task Repeat_preserves_staff_credentials_privileges_and_exact_counts()
    {
        await using var db = await Fresh();
        var admin = Staff();
        LocalStaff[] agents = [Staff(), Staff()];
        Assert.Equal(0, await Run(db, admin, agents));
        var users = await db.Users.AsNoTracking().OrderBy(u => u.Id).ToListAsync();
        Assert.Equal(3, users.Count);
        Assert.Single(users, u => u.BusinessRole == BusinessRole.Admin);
        var agentIds = users.Where(u => u.BusinessRole == BusinessRole.Agent).Select(u => u.Id).ToArray();
        Assert.Equal(2, agentIds.Length);
        Assert.Equal(agentIds, await db.Agents.OrderBy(a => a.AgentId).Select(a => a.AgentId).ToArrayAsync());
        foreach (var entry in agents.Prepend(admin))
        {
            var user = users.Single(u => u.Email == entry.Email);
            Assert.True(user.LockoutEnabled && !string.IsNullOrEmpty(user.SecurityStamp));
            Assert.Equal(AccountState.Active, user.AccountState);
            Assert.Equal(PasswordVerificationResult.Success,
                new PasswordHasher<ApplicationUser>().VerifyHashedPassword(user, user.PasswordHash!, entry.Password));
        }

        Assert.Equal(0, await Run(db, Staff(admin.Email), agents.Select(a => Staff(a.Email)).ToArray()));
        var after = await db.Users.AsNoTracking().OrderBy(u => u.Id).ToListAsync();
        Assert.Equal(3, after.Count);
        Assert.Equal(2, await db.Agents.CountAsync());
        Assert.True(users.Zip(after).All(pair => pair.First.Id == pair.Second.Id &&
            pair.First.SecurityStamp == pair.Second.SecurityStamp && pair.First.PasswordHash == pair.Second.PasswordHash &&
            pair.First.BusinessRole == pair.Second.BusinessRole));
    }

    [Fact]
    public async Task Existing_customer_cannot_gain_privileges_and_admin_cannot_be_replaced()
    {
        await using var db = await Fresh();
        var existing = SupportSqlFixture.User();
        db.Users.Add(existing);
        await db.SaveChangesAsync();
        var admin = Staff();
        Assert.Equal(1, await Run(db, admin, [Staff(existing.Email!.ToUpperInvariant())]));
        Assert.Equal(1, await Run(db, Staff(existing.Email), [Staff()]));
        Assert.Equal(BusinessRole.Customer, (await db.Users.AsNoTracking().SingleAsync()).BusinessRole);
        Assert.False(await db.Agents.AnyAsync());
        Assert.Equal(0, await Run(db, admin, [Staff()]));
        Assert.Equal(1, await Run(db, Staff(), [Staff()]));
        Assert.Equal(1, await db.Users.CountAsync(u => u.BusinessRole == BusinessRole.Admin));
        Assert.Equal(1, await db.Agents.CountAsync());
    }

    [Fact]
    public async Task Fixture_mismatch_and_agent_insert_failure_leave_zero_rows()
    {
        await using var db = await Fresh();
        Assert.Equal(1, await Run(db, Staff(), [Staff()], "cs000000000000"));
        Assert.False(await db.Users.AnyAsync());
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER [support].[RefuseAgent] ON [support].[AgentState] AFTER INSERT AS
            BEGIN
                THROW 51028, 'Injected AgentState failure.', 1;
            END
            """);
        Assert.Equal(1, await Run(db, Staff(), [Staff()]));
        Assert.False(await db.Users.AnyAsync());
        Assert.False(await db.Agents.AnyAsync());
    }

    [Fact]
    public async Task Concurrent_commands_serialize_first_admin_and_agent_creation()
    {
        await using var db = await Fresh();
        var admin = Staff();
        LocalStaff[] agents = [Staff()];
        var outcomes = await Task.WhenAll(Run(db, admin, agents), Run(db, admin, agents));
        Assert.Equal(new[] { 0, 0 }, outcomes);
        Assert.Equal(2, await db.Users.CountAsync());
        Assert.Equal(1, await db.Users.CountAsync(u => u.BusinessRole == BusinessRole.Admin));
        Assert.Equal(1, await db.Agents.CountAsync());
    }
}
