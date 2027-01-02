using System;
using System.Threading;
using System.Threading.Tasks;

namespace CustomerServiceChat.Modules.Identity;

// Internal proof between trusted adapters. Never bind this type from a request or return it to clients.
public sealed record SessionTicket(int UserId, Guid SessionId, BusinessRole Role, string SecurityStamp, DateTime TicketExpiresAt)
{
    public override string ToString() => nameof(SessionTicket);
}

public sealed record SessionView(int UserId, BusinessRole Role, string DisplayName, DateTime TicketExpiresAt,
    DateTime ExpiresAt, DateTime? IdleExpiresAt);

public interface ISessionValidator
{
    Task<SessionView?> ValidateAsync(SessionTicket ticket, CancellationToken cancellationToken);
}

public sealed record LoginGrant(SessionTicket Ticket, SessionView View)
{
    public override string ToString() => nameof(LoginGrant);
}

public interface IPortalSessions
{
    Task<LoginGrant?> LoginAsync(string email, string password, bool staffPortal, CancellationToken cancellationToken);
    Task<bool> RevokeAsync(SessionTicket ticket, CancellationToken cancellationToken);
}

// P0 never renews authority. Only an explicit fresh login creates a new session.
public static class SessionPolicy
{
    public static bool MatchesPortal(BusinessRole role, bool staffPortal) => staffPortal
        ? role is BusinessRole.Admin or BusinessRole.Agent
        : role == BusinessRole.Customer;

    public static DateTime TicketEnd(DateTime issuedAt) => issuedAt.AddMinutes(15);
    public static DateTime AbsoluteEnd(BusinessRole role, DateTime issuedAt) =>
        role == BusinessRole.Customer ? issuedAt.AddDays(7) : issuedAt.AddHours(8);

    public static DateTime? IdleEnd(BusinessRole role, DateTime lastActivityAt) =>
        role == BusinessRole.Customer ? null : lastActivityAt.AddMinutes(30);

    // Keep server authority independent from the shorter ticket clock.
    public static bool IsLive(BusinessRole role, DateTime issuedAt, DateTime lastActivityAt,
        DateTime expiresAt, DateTime now) =>
        now >= issuedAt && now < expiresAt && now < AbsoluteEnd(role, issuedAt) &&
        (IdleEnd(role, lastActivityAt) is not { } idle || now < idle);
}

public sealed class SessionStoreUnavailableException : Exception;
