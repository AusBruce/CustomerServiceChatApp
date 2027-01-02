using CustomerServiceChat.Sql.Conversations;
using CustomerServiceChat.Sql.Identity;
using Microsoft.EntityFrameworkCore;

namespace CustomerServiceChat.Sql.Messaging;

internal static class MessageMapping
{
    internal static void Configure(ModelBuilder model)
    {
        var messages = model.Entity<Message>();
        messages.ToTable("Message", table =>
        {
            table.HasTrigger("TR_Message_AppendOnly");
            table.UseSqlOutputClause(false);
            table.HasCheckConstraint("CK_Message_Sequence", "[Sequence] > 0");
            // Match the Unicode whitespace accepted by string.IsNullOrWhiteSpace.
            table.HasCheckConstraint("CK_Message_Shape", """
                ([Kind] = 1 AND [SenderId] IS NOT NULL AND [ClientMessageId] IS NOT NULL AND [Body] IS NOT NULL
                    AND DATALENGTH(TRIM(
                        NCHAR(9)+NCHAR(10)+NCHAR(11)+NCHAR(12)+NCHAR(13)+NCHAR(32)+NCHAR(133)+NCHAR(160)+
                        NCHAR(5760)+NCHAR(8192)+NCHAR(8193)+NCHAR(8194)+NCHAR(8195)+NCHAR(8196)+NCHAR(8197)+
                        NCHAR(8198)+NCHAR(8199)+NCHAR(8200)+NCHAR(8201)+NCHAR(8202)+NCHAR(8232)+NCHAR(8233)+
                        NCHAR(8239)+NCHAR(8287)+NCHAR(12288) FROM [Body] COLLATE Latin1_General_100_BIN2)) > 0)
                OR ([SenderId] IS NULL AND [ClientMessageId] IS NULL AND [Body] IS NULL AND
                    (([Kind] IN (2,4,5) AND [AssignmentId] IS NOT NULL) OR
                     ([Kind] = 3 AND [AssignmentId] IS NULL)))
                """);
        });
        messages.HasKey(m => m.MessageId);
        messages.Property(m => m.Body).HasConversion(value => TextStorage.WithinLimit(value, 2000), value => value);
        messages.HasOne<Conversation>().WithMany().HasForeignKey(m => m.CaseId);
        messages.HasOne<ApplicationUser>().WithMany().HasForeignKey(m => m.SenderId);
        messages.HasOne<ConversationAssignment>().WithMany()
            .HasForeignKey(m => new { m.CaseId, m.AssignmentId })
            .HasPrincipalKey(a => new { a.CaseId, a.AssignmentId });
        messages.HasIndex(m => new { m.CaseId, m.Sequence }).IsUnique()
            .IncludeProperties(m => new { m.Kind, m.SenderId, m.AssignmentId });
        messages.HasIndex(m => new { m.CaseId, m.SenderId, m.ClientMessageId }).IsUnique()
            .HasFilter("[ClientMessageId] IS NOT NULL");
        messages.HasIndex(m => new { m.AssignmentId, m.SenderId });
    }
}
