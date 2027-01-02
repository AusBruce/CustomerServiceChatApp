using CustomerServiceChat.Modules.Messaging;
using CustomerServiceChat.Sql;
using CustomerServiceChat.Sql.Conversations;
using CustomerServiceChat.Sql.Messaging;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;
using static CustomerServiceChat.IntegrationTests.Persistence.AppendHarness;
using static CustomerServiceChat.IntegrationTests.Persistence.CaseRows;

namespace CustomerServiceChat.IntegrationTests.Persistence;

[Collection(nameof(SupportSqlFixture))]
public sealed class MessageSchemaTests(SupportSqlFixture sql, ITestOutputHelper output)
{
    private static Message Post(long caseId, int? sender, Guid? logical, string? body, long sequence = 1,
        long? assignment = null, MessageKind kind = MessageKind.Human) => new()
    {
        CaseId = caseId, SenderId = sender, ClientMessageId = logical, Body = body, Kind = kind,
        Sequence = sequence, AssignmentId = assignment, SentAt = DateTime.UtcNow
    };

    private async Task<Conversation> WaitingCase()
    {
        var row = Waiting(await sql.InsertUser(), DateTime.UtcNow);
        await using var db = sql.Open();
        db.Add(row);
        await db.SaveChangesAsync();
        return row;
    }

    [Fact]
    public async Task Reject_missing_human_fields_system_payloads_and_unknown_kinds_in_SQL()
    {
        var row = await WaitingCase();
        var id = row.CaseId;
        var sender = row.CustomerId;
        var logical = Guid.NewGuid();
        foreach (var body in new[] { null, "", " ", "\r\n\t\u3000\u00a0" })
            await sql.Reject(Post(id, sender, logical, body), 547);
        await sql.Reject(Post(id, sender, null, "hello"), 547);
        await sql.Reject(Post(id, null, logical, "hello"), 547);
        await sql.Reject(Post(id, sender, logical, "hello", sequence: 0), 547);
        await sql.Reject(Post(id, -1, logical, "hello"), 547);
        await sql.Reject(Post(id, sender, null, null, kind: MessageKind.Cancelled), 547);
        await sql.Reject(Post(id, null, logical, null, kind: MessageKind.Cancelled), 547);
        await sql.Reject(Post(id, null, null, "body", kind: MessageKind.Cancelled), 547);
        await sql.Reject(Post(id, null, null, null, kind: MessageKind.Assigned), 547);
        await sql.Reject(Post(id, null, null, null, kind: (MessageKind)99), 547);
        await using var check = sql.Open();
        Assert.False(await check.Messages.AnyAsync(m => m.CaseId == id));
    }

    [Fact]
    public async Task Sequence_and_logical_keys_have_distinct_scopes_and_intervals_cannot_cross_cases()
    {
        var agent = await sql.Agent();
        var one = Active(await sql.InsertUser(), DateTime.UtcNow, agent, 1);
        var two = Active(await sql.InsertUser(), DateTime.UtcNow, agent, 2);
        var a = await sql.InsertActive(one);
        var b = await sql.InsertActive(two);
        var logical = Guid.NewGuid();
        var crossCase = await sql.Reject(Post(one.CaseId, agent, logical, "other case", assignment: b.AssignmentId), 547);
        await using (var db = sql.Open())
        {
            db.AddRange(Post(one.CaseId, agent, logical, "first", 1, a.AssignmentId),
                Post(one.CaseId, one.CustomerId, logical, "second", 2, a.AssignmentId),
                Post(two.CaseId, agent, logical, "first", 1, b.AssignmentId));
            await db.SaveChangesAsync();
        }
        var logicalError = await sql.Reject(Post(one.CaseId, agent, logical, "duplicate", 3, a.AssignmentId), 2601, 2627);
        var sequence = await sql.Reject(Post(one.CaseId, agent, Guid.NewGuid(), "duplicate", 2, a.AssignmentId), 2601, 2627);
        await using var check = sql.Open();
        Assert.Equal(3, await check.Messages.CountAsync(m => m.ClientMessageId == logical));
        var contents = await check.Messages.Where(m => m.CaseId == one.CaseId)
            .OrderBy(m => m.Sequence).Select(m => m.Body).ToListAsync();
        Assert.Equal(["first", "second"], contents);
        output.WriteLine($"SupportConstraint crossCase {crossCase}");
        output.WriteLine($"SupportConstraint logical {logicalError}");
        output.WriteLine($"SupportConstraint sequence {sequence}");
    }

    [Fact]
    public async Task Assigned_post_and_agent_reply_commit_one_clock_and_cannot_be_edited_or_deleted()
    {
        var row = Active(await sql.InsertUser(), DateTime.UtcNow, await sql.Agent(), 1);
        var interval = await sql.InsertActive(row);
        await using (var db = sql.Open())
            await Append(db, row.CaseId, null, null, null, interval.AssignmentId);
        await using (var db = sql.Open())
            await Append(db, row.CaseId, row.AgentId, Guid.NewGuid(), "reply", interval.AssignmentId);

        await using var attempts = sql.Open();
        var thread = attempts.Messages.Where(m => m.CaseId == row.CaseId);
        var edited = await Assert.ThrowsAsync<SqlException>(() =>
            thread.ExecuteUpdateAsync(fields => fields.SetProperty(m => m.Body, "changed")));
        Assert.Equal(51026, edited.Number);
        var deleted = await Assert.ThrowsAsync<SqlException>(() => thread.ExecuteDeleteAsync());
        Assert.Equal(51026, deleted.Number);
        await using var check = sql.Open();
        var messages = await check.Messages.Where(m => m.CaseId == row.CaseId).OrderBy(m => m.Sequence).ToListAsync();
        Assert.Equal(2, messages.Count);
        Assert.Equal(MessageKind.Assigned, messages[0].Kind);
        Assert.Null(messages[0].Body);
        Assert.Null(messages[0].SenderId);
        Assert.Null(messages[0].ClientMessageId);
        Assert.Equal(MessageKind.Human, messages[1].Kind);
        Assert.Equal("reply", messages[1].Body);
        Assert.Equal(DateTimeKind.Utc, messages[1].SentAt.Kind);
        var head = await check.Conversations.SingleAsync(c => c.CaseId == row.CaseId);
        Assert.Equal(2, head.LastSequence);
        Assert.Equal(2, head.Revision);
        Assert.Equal(messages[1].SentAt, head.FirstResponseAt);
        var saved = await check.Assignments.SingleAsync(a => a.CaseId == row.CaseId);
        Assert.Equal(messages[1].SentAt, saved.FirstReplyAt);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Failure_after_allocation_restores_head_both_reply_times_and_transcript(bool injected)
    {
        var row = Active(await sql.InsertUser(), DateTime.UtcNow, await sql.Agent(), 1);
        var interval = await sql.InsertActive(row);
        await using (var db = sql.Open())
        {
            Task Attempt() => Append(db, row.CaseId, row.AgentId, Guid.NewGuid(), injected ? "valid" : " ",
                interval.AssignmentId, failAfterAllocation: injected);
            if (injected) await Assert.ThrowsAsync<InjectedFailure>(Attempt);
            else
            {
                var error = await Assert.ThrowsAsync<DbUpdateException>(Attempt);
                Assert.Equal(547, Assert.IsType<SqlException>(error.InnerException).Number);
            }
        }
        await using var check = sql.Open();
        var head = await check.Conversations.SingleAsync(c => c.CaseId == row.CaseId);
        Assert.Equal(0, head.LastSequence);
        Assert.Equal(0, head.Revision);
        Assert.Null(head.FirstResponseAt);
        Assert.Null((await check.Assignments.SingleAsync(a => a.CaseId == row.CaseId)).FirstReplyAt);
        Assert.False(await check.Messages.AnyAsync(m => m.CaseId == row.CaseId));
        output.WriteLine($"SupportStream rollback empty head={head.LastSequence} revision={head.Revision}");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Concurrent_appends_are_ordered_and_matching_replays_advance_once(bool replay)
    {
        var row = await WaitingCase();
        var logical = Guid.NewGuid();
        await using var first = sql.Open();
        await using var second = sql.Open();
        await first.Database.OpenConnectionAsync();
        await second.Database.OpenConnectionAsync();
        Assert.NotEqual(((SqlConnection)first.Database.GetDbConnection()).ClientConnectionId,
            ((SqlConnection)second.Database.GetDbConnection()).ClientConnectionId);

        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<long> Submit(SupportDbContext db, Guid key)
        {
            await start.Task;
            return await Append(db, row.CaseId, row.CustomerId, key, "same content");
        }
        var race = Task.WhenAll(Submit(first, logical), Submit(second, replay ? logical : Guid.NewGuid()));
        start.SetResult();
        var ids = await race;
        Assert.Equal(replay, ids[0] == ids[1]);
        await using (var mismatch = sql.Open())
            await Assert.ThrowsAsync<ReplayConflict>(() =>
                Append(mismatch, row.CaseId, row.CustomerId, logical, "different content"));

        await using var check = sql.Open();
        var head = await check.Conversations.SingleAsync(c => c.CaseId == row.CaseId);
        var messages = await check.Messages.Where(m => m.CaseId == row.CaseId).OrderBy(m => m.Sequence).ToListAsync();
        Assert.Equal(replay ? 1 : 2, head.LastSequence);
        Assert.Equal(head.LastSequence, head.Revision);
        Assert.Equal(head.LastSequence, messages.Count);
        Assert.Equal(ids.Distinct().Order(), messages.Select(m => m.MessageId).Order());
        Assert.Equal(replay ? new long[] { 1 } : [1, 2], messages.Select(m => m.Sequence));
        Assert.Null(head.FirstResponseAt);
        var scenario = replay ? "replay" : "concurrent";
        var ordered = string.Join(",", messages.Select(m => m.Sequence));
        output.WriteLine($"SupportStream {scenario} {ordered} head={head.LastSequence} revision={head.Revision}");
    }
}
