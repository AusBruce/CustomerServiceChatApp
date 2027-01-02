namespace CustomerServiceChat.Modules.Conversations;

public enum ConversationStatus : byte
{
    Waiting = 1,
    Active = 2,
    Closed = 3,
    Cancelled = 4
}
