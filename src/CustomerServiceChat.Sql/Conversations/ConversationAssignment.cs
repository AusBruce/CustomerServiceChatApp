using CustomerServiceChat.Modules.Conversations;

namespace CustomerServiceChat.Sql.Conversations;

internal sealed class ConversationAssignment
{
    public long AssignmentId { get; private set; }
    public required long CaseId { get; init; }
    public required int AgentId { get; init; }
    public required byte Slot { get; init; }
    public required DateTime AcceptedAt { get; init; }
    public DateTime? FirstReplyAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public AssignmentEndReason? EndReason { get; set; }
    public byte[] Version { get; private set; } = [];
}
