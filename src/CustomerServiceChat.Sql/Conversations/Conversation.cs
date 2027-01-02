using CustomerServiceChat.Modules.Conversations;

namespace CustomerServiceChat.Sql.Conversations;

internal sealed class Conversation
{
    public long CaseId { get; private set; }
    public required int CustomerId { get; init; }
    public required Guid CreateId { get; init; }
    public required CaseCategory Category { get; init; }
    public string? OrderReference { get; init; }
    public required ConversationStatus Status { get; set; }
    public int? AgentId { get; set; }
    public byte? Slot { get; set; }
    public required DateTime CreatedAt { get; init; }
    public required DateTime CurrentQueuedAt { get; set; }
    public DateTime? FirstAssignedAt { get; set; }
    public DateTime? FirstResponseAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public long LastSequence { get; set; }
    public long Revision { get; set; }
    public long QueueEpoch { get; set; } = 1;
    public byte[] Version { get; private set; } = [];
}
