using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Sql;
using CustomerServiceChat.Sql.Conversations;
using CustomerServiceChat.Sql.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using static CustomerServiceChat.IntegrationTests.Persistence.CaseRows;
using static CustomerServiceChat.Modules.Conversations.ConversationOperation;

namespace CustomerServiceChat.IntegrationTests.Persistence;

[Collection(nameof(SupportSqlFixture))]
public sealed class ConversationAccessTests(SupportSqlFixture sql)
{
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2027, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private readonly Clock clock = new();
    private DateTime Now => clock.GetUtcNow().UtcDateTime;

    private ServiceProvider Services() => new ServiceCollection()
        .AddSingleton<TimeProvider>(clock)
        .AddScoped(_ => sql.Open())
        .AddPortalSessions()
        .AddConversationAccess()
        .BuildServiceProvider(validateScopes: true);

    private async Task<SessionTicket> SignIn(BusinessRole role)
    {
        int id = role == BusinessRole.Agent ? await sql.Agent() : await sql.InsertUser(role);
        await using var db = sql.Open();
        var user = await db.Users.SingleAsync(u => u.Id == id);
        user.SecurityStamp = Guid.NewGuid().ToString("N");
        var session = new UserSession
        {
            SessionId = Guid.NewGuid(), UserId = id, IssuedAt = Now, LastActivityAt = Now,
            ExpiresAt = role == BusinessRole.Customer ? Now.AddDays(7) : Now.AddHours(8)
        };
        db.Sessions.Add(session);
        await db.SaveChangesAsync();
        return new SessionTicket(id, session.SessionId, role, user.SecurityStamp, Now.AddMinutes(15));
    }

    private static void End(Conversation row, ConversationAssignment interval, DateTime at, bool close)
    {
        interval.EndedAt = at;
        row.AgentId = null;
        row.Slot = null;
        if (close)
        {
            row.Status = ConversationStatus.Closed;
            row.ClosedAt = row.EndedAt = at;
            interval.EndReason = AssignmentEndReason.Closed;
        }
        else
        {
            row.Status = ConversationStatus.Waiting;
            row.CurrentQueuedAt = at;
            row.QueueEpoch++;
            interval.EndReason = AssignmentEndReason.AgentDisconnected;
        }
    }

    [Fact]
    public async Task S11_Only_the_owner_and_final_agent_can_read_the_closed_case_after_reload()
    {
        var owner = await SignIn(BusinessRole.Customer);
        var stranger = await SignIn(BusinessRole.Customer);
        var first = await SignIn(BusinessRole.Agent);
        var second = await SignIn(BusinessRole.Agent);
        var admin = await SignIn(BusinessRole.Admin);
        var row = Active(owner.UserId, Now, first.UserId, 1);
        var earlier = await sql.InsertActive(row);

        await using var services = Services();
        await using var scope = services.CreateAsyncScope();
        var policy = scope.ServiceProvider.GetRequiredService<IConversationAccess>();
        long id = row.CaseId;
        Assert.True(await policy.AuthorizeAsync(first, id, Subscribe, earlier.AssignmentId));
        Assert.False(await policy.AuthorizeAsync(second, id, Read));
        Assert.False(await policy.AuthorizeAsync(stranger, id, Read));
        Assert.False(await policy.AuthorizeAsync(admin, id, Read));
        Assert.False(await policy.AuthorizeAsync(owner, -1, Read));

        await using var writer = sql.Open();
        writer.Attach(row);
        writer.Attach(earlier);
        End(row, earlier, Now.AddMinutes(1), close: false);
        await writer.SaveChangesAsync();
        Assert.False(await policy.AuthorizeAsync(first, id, Read));
        Assert.False(await policy.AuthorizeAsync(first, id, Subscribe, earlier.AssignmentId));
        Assert.True(await policy.AuthorizeAsync(owner, id, Send));

        row.Status = ConversationStatus.Active;
        row.AgentId = second.UserId;
        row.Slot = 2;
        var last = new ConversationAssignment { CaseId = id, AgentId = second.UserId, Slot = 2, AcceptedAt = Now.AddMinutes(2) };
        writer.Add(last);
        await writer.SaveChangesAsync();
        Assert.False(await policy.AuthorizeAsync(first, id, Send, earlier.AssignmentId));
        Assert.True(await policy.AuthorizeAsync(second, id, Send, last.AssignmentId));
        Assert.False(await policy.AuthorizeAsync(owner, id, Close, earlier.AssignmentId));
        Assert.True(await policy.AuthorizeAsync(owner, id, Close, last.AssignmentId));

        End(row, last, Now.AddMinutes(3), close: true);
        await writer.SaveChangesAsync();
        await using var reload = services.CreateAsyncScope();
        var direct = reload.ServiceProvider.GetRequiredService<IConversationAccess>();
        Assert.True(await direct.AuthorizeAsync(owner, id, Read));
        Assert.True(await direct.AuthorizeAsync(second, id, Read));
        Assert.False(await direct.AuthorizeAsync(first, id, Read));
        Assert.False(await direct.AuthorizeAsync(admin, id, Read));
        Assert.False(await direct.AuthorizeAsync(stranger, id, Read));
        Assert.False(await direct.AuthorizeAsync(second, id, Read, earlier.AssignmentId));
        foreach (var action in new[] { Subscribe, Send, Close, Cancel })
        {
            Assert.False(await policy.AuthorizeAsync(owner, id, action, last.AssignmentId));
            Assert.False(await policy.AuthorizeAsync(second, id, action, last.AssignmentId));
        }
    }

    [Fact]
    public async Task Same_agent_must_use_the_new_assignment_and_loses_cancelled_access()
    {
        var owner = await SignIn(BusinessRole.Customer);
        var agent = await SignIn(BusinessRole.Agent);
        var row = Active(owner.UserId, Now, agent.UserId, 1);
        var earlier = await sql.InsertActive(row);
        await using var services = Services();
        await using var scope = services.CreateAsyncScope();
        var policy = scope.ServiceProvider.GetRequiredService<IConversationAccess>();
        await using var writer = sql.Open();
        writer.Attach(row);
        writer.Attach(earlier);
        End(row, earlier, Now.AddMinutes(1), close: false);
        await writer.SaveChangesAsync();
        row.Status = ConversationStatus.Active;
        row.AgentId = agent.UserId;
        row.Slot = 1;
        var next = new ConversationAssignment { CaseId = row.CaseId, AgentId = agent.UserId, Slot = 1, AcceptedAt = Now.AddMinutes(2) };
        writer.Add(next);
        await writer.SaveChangesAsync();
        foreach (var action in new[] { Read, Subscribe, Send, Close })
        {
            Assert.False(await policy.AuthorizeAsync(agent, row.CaseId, action, earlier.AssignmentId));
            Assert.True(await policy.AuthorizeAsync(agent, row.CaseId, action, next.AssignmentId));
        }
        End(row, next, Now.AddMinutes(3), close: false);
        await writer.SaveChangesAsync();
        Assert.True(await policy.AuthorizeAsync(owner, row.CaseId, Cancel));
        row.Status = ConversationStatus.Cancelled;
        row.CancelledAt = row.EndedAt = Now.AddMinutes(4);
        await writer.SaveChangesAsync();
        Assert.True(await policy.AuthorizeAsync(owner, row.CaseId, Read));
        Assert.False(await policy.AuthorizeAsync(owner, row.CaseId, Send));
        Assert.False(await policy.AuthorizeAsync(agent, row.CaseId, Read));
    }

    [Fact]
    public async Task Policy_observes_rollback_committed_revocation_and_ticket_expiry_in_one_scope()
    {
        var owner = await SignIn(BusinessRole.Customer);
        var agent = await SignIn(BusinessRole.Agent);
        var row = Active(owner.UserId, Now, agent.UserId, 1);
        var interval = await sql.InsertActive(row);
        await using var services = Services();
        await using var scope = services.CreateAsyncScope();
        var policy = scope.ServiceProvider.GetRequiredService<IConversationAccess>();
        var db = scope.ServiceProvider.GetRequiredService<SupportDbContext>();
        var id = row.CaseId;
        Assert.True(await policy.AuthorizeAsync(owner, id, Read));
        Assert.False(await policy.AuthorizeAsync(owner with { Role = BusinessRole.Agent }, id, Read));
        Assert.False(await policy.AuthorizeAsync(agent with { UserId = owner.UserId }, id, Read));
        Assert.False(await policy.AuthorizeAsync(agent with { SessionId = Guid.NewGuid() }, id, Read));
        Assert.False(await policy.AuthorizeAsync(agent with { SecurityStamp = Guid.NewGuid().ToString() }, id, Read));

        await using (var transaction = await db.Database.BeginTransactionAsync())
        {
            await db.Assignments.Where(a => a.AssignmentId == interval.AssignmentId)
                .ExecuteUpdateAsync(set => set.SetProperty(a => a.Slot, (byte)2));
            Assert.False(await policy.AuthorizeAsync(agent, id, Send, interval.AssignmentId));
            await transaction.RollbackAsync();
        }
        Assert.True(await policy.AuthorizeAsync(agent, id, Send, interval.AssignmentId));
        await using var writer = sql.Open();
        var session = await writer.Sessions.SingleAsync(s => s.SessionId == agent.SessionId);
        session.RevokedAt = Now;
        await writer.SaveChangesAsync();
        Assert.False(await policy.AuthorizeAsync(agent, id, Subscribe, interval.AssignmentId));
        Assert.False(await policy.AuthorizeAsync(agent, id, Read));
        clock.Now = new DateTimeOffset(owner.TicketExpiresAt.AddTicks(-1));
        Assert.True(await policy.AuthorizeAsync(owner, id, Read));
        clock.Now = clock.Now.AddTicks(1);
        Assert.False(await policy.AuthorizeAsync(owner, id, Read));
        Assert.Equal(session.IssuedAt, (await db.Sessions.SingleAsync(s => s.SessionId == agent.SessionId)).LastActivityAt);
        Assert.Empty(await db.Messages.Where(m => m.CaseId == id).ToListAsync());
    }
}
