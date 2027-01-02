using CustomerServiceChat.Modules.Messaging;

namespace CustomerServiceChat.Sql.Messaging;

internal sealed class Message
{
    public long MessageId { get; private set; }
    public required long CaseId { get; init; }
    public int? SenderId { get; init; }
    public long? AssignmentId { get; init; }
    public required long Sequence { get; init; }
    public Guid? ClientMessageId { get; init; }
    public required MessageKind Kind { get; init; }
    public string? Body { get; init; }
    public required DateTime SentAt { get; init; }
}
