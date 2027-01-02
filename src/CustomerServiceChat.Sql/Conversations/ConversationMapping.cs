using CustomerServiceChat.Sql.Agents;
using CustomerServiceChat.Sql.Identity;
using Microsoft.EntityFrameworkCore;

namespace CustomerServiceChat.Sql.Conversations;

internal static class ConversationMapping
{
    internal static void Configure(ModelBuilder model)
    {
        var cases = model.Entity<Conversation>();
        cases.ToTable("Conversation", table =>
        {
            table.HasCheckConstraint("CK_Case_Category", "[Category] BETWEEN 1 AND 6");
            table.HasCheckConstraint("CK_Case_Counters", "[LastSequence] >= 0 AND [Revision] >= 0 AND [QueueEpoch] >= 1");
            table.HasCheckConstraint("CK_Case_Owner", """
                ([Status] = 2 AND [AgentId] IS NOT NULL AND [Slot] IS NOT NULL AND [Slot] BETWEEN 1 AND 3)
                OR ([Status] IN (1,3,4) AND [AgentId] IS NULL AND [Slot] IS NULL)
                """);
            table.HasCheckConstraint("CK_Case_Terminal", """
                ([Status] IN (1,2) AND [ClosedAt] IS NULL AND [CancelledAt] IS NULL AND [EndedAt] IS NULL)
                OR ([Status] = 3 AND [ClosedAt] IS NOT NULL AND [CancelledAt] IS NULL
                    AND [EndedAt] IS NOT NULL AND [EndedAt] = [ClosedAt])
                OR ([Status] = 4 AND [CancelledAt] IS NOT NULL AND [ClosedAt] IS NULL
                    AND [EndedAt] IS NOT NULL AND [EndedAt] = [CancelledAt])
                """);
        });
        cases.HasKey(c => c.CaseId);
        cases.Property(c => c.Version).IsRowVersion();
        cases.Property(c => c.OrderReference).HasConversion(value => TextStorage.WithinLimit(value, 50), value => value);
        cases.HasOne<ApplicationUser>().WithMany().HasForeignKey(c => c.CustomerId);
        cases.HasOne<AgentState>().WithMany().HasForeignKey(c => c.AgentId);
        cases.HasIndex(c => new { c.CustomerId, c.CreateId }).IsUnique();
        cases.HasIndex(c => c.CustomerId).IsUnique().HasFilter("[EndedAt] IS NULL");
        cases.HasIndex(c => new { c.AgentId, c.Slot }).IsUnique().HasFilter("[AgentId] IS NOT NULL");
        cases.HasIndex(c => new { c.CurrentQueuedAt, c.CaseId }).HasFilter("[Status] = 1");
        cases.HasIndex(c => new { c.AgentId, c.Status, c.FirstAssignedAt, c.CaseId });
        cases.HasIndex(c => new { c.CustomerId, c.EndedAt, c.CaseId }).IsDescending(false, true, true);
        cases.HasIndex(c => new { c.CreatedAt, c.CaseId })
            .IncludeProperties(c => new { c.Status, c.Category, c.FirstAssignedAt, c.FirstResponseAt, c.EndedAt });
        cases.HasIndex(c => new { c.ClosedAt, c.CaseId });
        // Index a bounded prefix, then compare the full reference if a lookup needs exact equality.
        cases.Property<string>("OrderReferencePrefix").HasComputedColumnSql(
            "CONVERT(nvarchar(100), [OrderReference])", stored: true).HasMaxLength(100);
        cases.HasIndex("OrderReferencePrefix", nameof(Conversation.CreatedAt), nameof(Conversation.CaseId));

        var intervals = model.Entity<ConversationAssignment>();
        intervals.ToTable("ConversationAssignment", table =>
        {
            table.HasCheckConstraint("CK_Assignment_Slot", "[Slot] BETWEEN 1 AND 3");
            table.HasCheckConstraint("CK_Assignment_End", """
                ([EndedAt] IS NULL AND [EndReason] IS NULL)
                OR ([EndedAt] IS NOT NULL AND [EndReason] IS NOT NULL
                    AND [EndReason] IN (1,2,3) AND [EndedAt] >= [AcceptedAt])
                """);
        });
        intervals.HasKey(a => a.AssignmentId);
        intervals.HasAlternateKey(a => new { a.CaseId, a.AssignmentId });
        intervals.HasOne<Conversation>().WithMany().HasForeignKey(a => a.CaseId);
        intervals.HasOne<AgentState>().WithMany().HasForeignKey(a => a.AgentId);
        intervals.Property(a => a.Version).IsRowVersion();
        intervals.HasIndex(a => a.CaseId).IsUnique().HasFilter("[EndedAt] IS NULL");
        intervals.HasIndex(a => new { a.AgentId, a.CaseId });
        intervals.HasIndex(a => new { a.AgentId, a.EndReason, a.EndedAt, a.CaseId })
            .IsDescending(false, false, true, true);
        intervals.HasIndex(a => new { a.AcceptedAt, a.AssignmentId }).IncludeProperties(a => new { a.AgentId, a.FirstReplyAt });
    }
}
