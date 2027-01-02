using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Sql;
using CustomerServiceChat.Sql.Conversations;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;
using static CustomerServiceChat.IntegrationTests.Persistence.CaseRows;

namespace CustomerServiceChat.IntegrationTests.Persistence;

[Collection(nameof(SupportSqlFixture))]
public sealed class ConversationSchemaTests(SupportSqlFixture sql)
{
    [Fact]
    public async Task Finishing_a_case_releases_the_customer_but_never_the_create_id()
    {
        var customer = await sql.InsertUser();
        var now = DateTime.UtcNow;
        var original = Waiting(customer, now);
        await using var db = sql.Open();
        db.Add(original);
        await db.SaveChangesAsync();
        await sql.Reject(Waiting(customer, now), 2601, 2627);
        original.Status = ConversationStatus.Cancelled;
        original.CancelledAt = original.EndedAt = now.AddSeconds(1);
        await db.SaveChangesAsync();
        await sql.Reject(Waiting(customer, now, original.CreateId), 2601, 2627);
        db.Add(Waiting(customer, now.AddSeconds(2)));
        await db.SaveChangesAsync();
        await using var check = sql.Open();
        Assert.Equal(2, await check.Conversations.CountAsync(c => c.CustomerId == customer));
        Assert.Single(await check.Conversations.Where(c => c.CustomerId == customer && c.EndedAt == null).ToListAsync());
    }

    [Fact]
    public async Task Reject_missing_active_owner_bad_slots_and_inconsistent_terminal_shapes()
    {
        var customer = await sql.InsertUser();
        var agent = await sql.Agent();
        var now = DateTime.UtcNow;
        var missingAgent = Active(customer, now, agent, 1);
        missingAgent.AgentId = null;
        var missingSlot = Active(customer, now, agent, 1);
        missingSlot.Slot = null;
        var waiting = Active(customer, now, agent, 1);
        waiting.Status = ConversationStatus.Waiting;
        var ended = Waiting(customer, now);
        ended.EndedAt = now;
        foreach (var row in new[] { missingAgent, missingSlot, waiting, ended, Active(customer, now, agent, 0),
                     Active(customer, now, agent, 4) })
            await sql.Reject(row, 547);

        foreach (var status in new[] { ConversationStatus.Closed, ConversationStatus.Cancelled })
        {
            var terminal = Waiting(customer, now);
            terminal.Status = status;
            await sql.Reject(terminal, 547);
            terminal.EndedAt = now;
            await sql.Reject(terminal, 547);
            terminal.ClosedAt = terminal.CancelledAt = now;
            await sql.Reject(terminal, 547);
            if (status == ConversationStatus.Closed) terminal.CancelledAt = null;
            else terminal.ClosedAt = null;
            terminal.EndedAt = null;
            await sql.Reject(terminal, 547);
            terminal.EndedAt = now.AddSeconds(1);
            await sql.Reject(terminal, 547);
        }
    }

    [Fact]
    public async Task Open_intervals_are_unique_and_end_pairs_are_checked_in_SQL()
    {
        var now = DateTime.UtcNow;
        var row = Active(await sql.InsertUser(), now, await sql.Agent(), 1);
        var current = await sql.InsertActive(row);
        var missingEnd = Interval(row);
        await sql.Reject(Interval(row), 2601, 2627);
        var invalid = Interval(row);
        invalid.EndedAt = now;
        await sql.Reject(invalid, 547);
        await using var db = sql.Open();
        db.Attach(current);
        db.Attach(row);
        current.EndedAt = row.EndedAt = row.ClosedAt = now.AddSeconds(1);
        current.EndReason = AssignmentEndReason.Closed;
        row.Status = ConversationStatus.Closed;
        row.Slot = null;
        row.AgentId = null;
        await db.SaveChangesAsync();

        invalid = missingEnd;
        invalid.EndReason = AssignmentEndReason.Closed;
        await sql.Reject(invalid, 547);
        invalid.EndedAt = now.AddSeconds(-1);
        await sql.Reject(invalid, 547);
        invalid.EndedAt = now;
        invalid.EndReason = (AssignmentEndReason)99;
        await sql.Reject(invalid, 547);
        var denied = await Assert.ThrowsAsync<SqlException>(() =>
            db.Conversations.Where(c => c.CaseId == row.CaseId).ExecuteDeleteAsync());
        Assert.Equal(547, denied.Number);
    }

    [Fact]
    public async Task Stale_update_from_an_independent_context_is_rejected()
    {
        var row = Waiting(await sql.InsertUser(), DateTime.UtcNow);
        await using var first = sql.Open();
        first.Add(row);
        await first.SaveChangesAsync();
        await using var second = sql.Open();
        var stale = await second.Conversations.SingleAsync(c => c.CaseId == row.CaseId);
        row.Revision++;
        await first.SaveChangesAsync();
        stale.Revision += 2;
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
        await using var check = sql.Open();
        var persisted = await check.Conversations.SingleAsync(c => c.CaseId == row.CaseId);
        Assert.Equal(1, persisted.Revision);
        Assert.NotEqual(stale.Version, persisted.Version);
    }

    [Fact]
    public async Task Exactly_one_of_two_connections_can_commit_the_last_slot()
    {
        var agent = await sql.Agent();
        var time = DateTime.UtcNow;
        for (byte slot = 1; slot < 3; slot++)
            await sql.InsertActive(Active(await sql.InsertUser(), time, agent, slot));
        var one = Waiting(await sql.InsertUser(), time);
        var two = Waiting(await sql.InsertUser(), time);
        await using (var seed = sql.Open())
        {
            seed.AddRange(one, two);
            await seed.SaveChangesAsync();
        }

        await using var first = sql.Open();
        await using var second = sql.Open();
        await first.Database.OpenConnectionAsync();
        await second.Database.OpenConnectionAsync();
        Assert.NotEqual(((SqlConnection)first.Database.GetDbConnection()).ClientConnectionId,
            ((SqlConnection)second.Database.GetDbConnection()).ClientConnectionId);
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<bool> Compete(SupportDbContext db, Conversation row)
        {
            db.Attach(row);
            row.Status = ConversationStatus.Active;
            row.AgentId = agent;
            row.Slot = 3;
            row.FirstAssignedAt = time;
            db.Add(Interval(row));
            await start.Task;
            try
            {
                await db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return false;
            }
        }
        var race = Task.WhenAll(Compete(first, one), Compete(second, two));
        start.SetResult();
        var results = await race;
        Assert.NotEqual(results[0], results[1]);
        await using var check = sql.Open();
        var active = await check.Conversations.Where(c => c.AgentId == agent).OrderBy(c => c.Slot).ToListAsync();
        Assert.Equal(new byte?[] { 1, 2, 3 }, active.Select(c => c.Slot));
        Assert.Equal(results[0] ? one.CaseId : two.CaseId, active[2].CaseId);
        var loser = results[0] ? two.CaseId : one.CaseId;
        Assert.Equal(ConversationStatus.Waiting, (await check.Conversations.SingleAsync(c => c.CaseId == loser)).Status);
        var open = await check.Assignments.Where(a => a.AgentId == agent && a.EndedAt == null).OrderBy(a => a.Slot).ToListAsync();
        Assert.Equal(active.Select(c => (c.CaseId, c.Slot)), open.Select(a => (a.CaseId, (byte?)a.Slot)));
    }
}
