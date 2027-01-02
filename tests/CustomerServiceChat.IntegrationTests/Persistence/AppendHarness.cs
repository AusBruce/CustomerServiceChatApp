using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Modules.Messaging;
using CustomerServiceChat.Sql;
using CustomerServiceChat.Sql.Messaging;
using Microsoft.EntityFrameworkCore;

namespace CustomerServiceChat.IntegrationTests.Persistence;

// Test-only stream writer. Fixtures supply authorized participants. No HTTP, sessions or notifications.
internal static class AppendHarness
{
    internal sealed class InjectedFailure : Exception;
    internal sealed class ReplayConflict : Exception;

    internal static async Task<long> Append(SupportDbContext db, long caseId, int? sender,
        Guid? logicalId, string? body, long? assignment = null, bool failAfterAllocation = false)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        // Reserve participating users and agent state before the case. Abort on a changed hint.
        var hint = await db.Conversations.AsNoTracking().Where(c => c.CaseId == caseId)
            .Select(c => new { c.CustomerId, c.AgentId }).SingleAsync();
        var participants = new int?[] { hint.CustomerId, hint.AgentId };
        foreach (var id in participants.OfType<int>().Order())
            await db.Users.FromSql($"SELECT * FROM [support].[ApplicationUser] WITH (UPDLOCK,HOLDLOCK,INDEX(PK_ApplicationUser)) WHERE UserId = {id}").SingleAsync();
        if (hint.AgentId is int agent)
            await db.Agents.FromSql($"SELECT * FROM [support].[AgentState] WITH (UPDLOCK,HOLDLOCK,INDEX(PK_AgentState)) WHERE AgentId = {agent}").SingleAsync();

        var row = await db.Conversations.FromSql($"SELECT * FROM [support].[Conversation] WITH (UPDLOCK,HOLDLOCK,INDEX(PK_Conversation)) WHERE CaseId = {caseId}").SingleAsync();
        if (row.CustomerId != hint.CustomerId || row.AgentId != hint.AgentId ||
            row.Status is not (ConversationStatus.Waiting or ConversationStatus.Active))
            throw new InvalidOperationException("Case changed during the fixture.");
        var current = await db.Assignments.SingleOrDefaultAsync(a => a.CaseId == caseId && a.EndedAt == null);
        if (row.AgentId != current?.AgentId || row.Slot != current?.Slot || assignment != current?.AssignmentId)
            throw new InvalidOperationException("Invalid assignment.");
        if (sender.HasValue)
        {
            if (!participants.Contains(sender)) throw new InvalidOperationException("Unknown participant.");
            var previous = await db.Messages.SingleOrDefaultAsync(m =>
                m.CaseId == caseId && m.SenderId == sender && m.ClientMessageId == logicalId);
            if (previous != null)
            {
                if (previous.Body != body || previous.AssignmentId != assignment) throw new ReplayConflict();
                await transaction.CommitAsync();
                return previous.MessageId;
            }
        }
        var now = await db.Database.SqlQueryRaw<DateTime>("SELECT SYSUTCDATETIME() AS [Value]").SingleAsync();
        now = DateTime.SpecifyKind(now, DateTimeKind.Utc);
        row.LastSequence++;
        row.Revision++;
        if (sender.HasValue && sender == row.AgentId)
        {
            row.FirstResponseAt ??= now;
            current!.FirstReplyAt ??= now;
        }
        await db.SaveChangesAsync();
        if (failAfterAllocation) throw new InjectedFailure();
        var message = new Message
        {
            CaseId = caseId, AssignmentId = assignment, SenderId = sender, Kind = sender.HasValue
                ? MessageKind.Human : MessageKind.Assigned,
            Sequence = row.LastSequence, SentAt = now, ClientMessageId = logicalId, Body = body
        };
        db.Add(message);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return message.MessageId;
    }
}
