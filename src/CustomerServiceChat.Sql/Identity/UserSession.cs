namespace CustomerServiceChat.Sql.Identity;

internal sealed class UserSession
{
    public required Guid SessionId { get; init; }
    public required int UserId { get; init; }
    public required DateTime IssuedAt { get; init; }
    public required DateTime LastActivityAt { get; set; }
    public required DateTime ExpiresAt { get; init; }
    public DateTime? RevokedAt { get; set; }
    public byte[] Version { get; private set; } = [];
}
