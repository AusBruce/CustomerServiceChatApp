using System.Data;
using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Modules.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerServiceChat.Sql;

public static class ConversationAccessRegistration
{
    public static IServiceCollection AddConversationAccess(this IServiceCollection services) =>
        services.AddScoped<IConversationAccess, ConversationAccess>();
}

internal sealed class ConversationAccess(
    SupportDbContext db, ISessionValidator sessions, TimeProvider clock) : IConversationAccess
{
    public async Task<bool> AuthorizeAsync(SessionTicket ticket, long caseId, ConversationOperation operation,
        long? expectedAssignmentId = null, CancellationToken cancellationToken = default)
    {
        // Keep the account and session stable while checking the case. A command that already
        // reserved the relevant rows must use its own transaction through the same scoped context.
        await using var read = db.Database.CurrentTransaction is null
            ? await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken)
            : null;
        var actor = await sessions.ValidateAsync(ticket, cancellationToken);
        if (actor is null || actor.Role == BusinessRole.Admin) return false;

        // Historical releases never confer authority. More than one candidate means inconsistent
        // ownership and must not let either assignee through.
        var candidates = await (
            from c in db.Conversations.AsNoTracking()
            where c.CaseId == caseId
            from a in db.Assignments.AsNoTracking().Where(a => a.CaseId == c.CaseId &&
                (a.EndedAt == null || a.EndReason == AssignmentEndReason.Closed)).DefaultIfEmpty()
            select new { c.CustomerId, c.Status, c.AgentId, c.Slot, c.ClosedAt, Assignment = a }
        ).Take(2).ToListAsync(cancellationToken);
        if (candidates.Count != 1) return false;

        var row = candidates[0];
        var interval = row.Assignment;
        bool consistent = row.Status switch
        {
            ConversationStatus.Active => interval is { EndedAt: null } &&
                interval.AgentId == row.AgentId && interval.Slot == row.Slot,
            ConversationStatus.Closed => interval is { EndReason: AssignmentEndReason.Closed } &&
                interval.EndedAt == row.ClosedAt,
            ConversationStatus.Waiting or ConversationStatus.Cancelled => interval is null,
            _ => false
        };
        if (!consistent) return false;
        var participants = new ConversationParticipants(row.CustomerId, row.Status,
            interval?.AgentId, interval?.AssignmentId);

        // A blocked case lookup may have crossed a deadline since session validation.
        var now = clock.GetUtcNow().UtcDateTime;
        return now < actor.TicketExpiresAt && now < actor.ExpiresAt &&
            (actor.IdleExpiresAt is null || now < actor.IdleExpiresAt) &&
            participants.Allows(actor, operation, expectedAssignmentId);
    }
}
