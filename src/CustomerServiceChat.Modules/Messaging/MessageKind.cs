namespace CustomerServiceChat.Modules.Messaging;

public enum MessageKind : byte
{
    Human = 1,
    Assigned = 2,
    Cancelled = 3,
    Closed = 4,
    Requeued = 5
}
