namespace CustomerServiceChat.Modules.Identity;

// Zero is deliberately invalid for the persisted codes.
public enum BusinessRole : byte
{
    Customer = 1,
    Agent = 2,
    Admin = 3
}
