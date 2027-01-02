using CustomerServiceChat.Modules.Agents;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Sql.Agents;
using CustomerServiceChat.Sql.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;
using static CustomerServiceChat.IntegrationTests.Persistence.SupportSqlFixture;

namespace CustomerServiceChat.IntegrationTests.Persistence;

[Collection(nameof(SupportSqlFixture))]
public sealed class IdentitySchemaTests(SupportSqlFixture sql)
{
    [Fact]
    public async Task Normalized_keys_are_unique_and_names_mirror_email()
    {
        await using var db = sql.Open();
        var original = User();
        db.Add(original);
        await db.SaveChangesAsync();
        var duplicate = User();
        duplicate.UserName = duplicate.Email = original.Email!.ToUpperInvariant();
        duplicate.NormalizedUserName = duplicate.NormalizedEmail = original.NormalizedEmail;
        await sql.Reject(duplicate, 2601, 2627);

        // Both normalized values must agree, so a valid duplicate collides on both indexes.
        var indexes = await db.Database.SqlQueryRaw<string>("""
            SELECT c.name AS [Value] FROM sys.indexes i
            JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
            JOIN sys.columns c ON c.object_id=i.object_id AND c.column_id=ic.column_id
            WHERE i.object_id=OBJECT_ID('support.ApplicationUser') AND i.is_unique=1
              AND i.has_filter=0 AND ic.key_ordinal=1 AND c.name IN ('NormalizedEmail','NormalizedUserName')
            ORDER BY c.name
            """).ToListAsync();
        Assert.Equal(["NormalizedEmail", "NormalizedUserName"], indexes);
        var inconsistent = User();
        inconsistent.UserName = "other@example.invalid";
        await sql.Reject(inconsistent, 547);
        inconsistent = User();
        inconsistent.NormalizedUserName = "OTHER@EXAMPLE.INVALID";
        await sql.Reject(inconsistent, 547);
    }

    [Fact]
    public async Task One_checked_business_role_and_only_agent_accounts_can_have_agent_state()
    {
        await sql.Reject(User((BusinessRole)99), 547);
        var invalid = User();
        invalid.AccountState = (AccountState)99;
        await sql.Reject(invalid, 547);
        var customer = await sql.InsertUser();
        await sql.Reject(new AgentState { AgentId = customer, Preference = AgentPreference.Available }, 547);
        await sql.Reject(new AgentState
        {
            AgentId = customer, BusinessRole = BusinessRole.Customer, Preference = AgentPreference.Available
        }, 547);
        var id = await sql.InsertUser(BusinessRole.Agent);
        await using var db = sql.Open();
        db.Agents.Add(new AgentState { AgentId = id, Preference = AgentPreference.Available });
        await db.SaveChangesAsync();
        await using var stale = sql.Open();
        var old = await stale.Agents.SingleAsync(a => a.AgentId == id);
        var agent = await db.Agents.SingleAsync(a => a.AgentId == id);
        agent.Preference = AgentPreference.Away;
        await db.SaveChangesAsync();
        Assert.NotEqual(old.Version, agent.Version);
        old.PresenceGeneration++;
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => stale.SaveChangesAsync());
        await using var check = sql.Open();
        Assert.Equal(AgentPreference.Away, (await check.Agents.SingleAsync(a => a.AgentId == id)).Preference);
    }

    [Fact]
    public async Task Session_requires_a_user_blocks_deletion_and_detects_stale_activity()
    {
        var now = DateTime.UtcNow;
        UserSession Session(int id) => new()
        {
            UserId = id, SessionId = Guid.NewGuid(), IssuedAt = now, LastActivityAt = now, ExpiresAt = now.AddHours(1)
        };
        await sql.Reject(Session(-1), 547);
        var id = await sql.InsertUser();
        await using var first = sql.Open();
        var session = Session(id);
        first.Add(session);
        await first.SaveChangesAsync();
        var denied = await Assert.ThrowsAsync<SqlException>(() =>
            first.Users.Where(u => u.Id == id).ExecuteDeleteAsync());
        Assert.Equal(547, denied.Number);

        await using var second = sql.Open();
        var stale = await second.Sessions.SingleAsync(s => s.SessionId == session.SessionId);
        Assert.Equal(DateTimeKind.Utc, stale.IssuedAt.Kind);
        session.RevokedAt = now.AddMinutes(2);
        await first.SaveChangesAsync();
        Assert.NotEqual(stale.Version, session.Version);
        stale.LastActivityAt = now.AddMinutes(3);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
        await using var check = sql.Open();
        var actual = await check.Sessions.SingleAsync(s => s.SessionId == session.SessionId);
        Assert.Equal(now, actual.LastActivityAt);
        Assert.Equal(session.RevokedAt, actual.RevokedAt);
    }
}
