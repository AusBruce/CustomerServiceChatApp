namespace CustomerServiceChat.Modules.Identity;

public enum AccountState : byte
{
    PendingActivation = 1,
    Active = 2,
    Disabled = 3
}
