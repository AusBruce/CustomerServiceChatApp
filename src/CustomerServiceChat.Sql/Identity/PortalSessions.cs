using CustomerServiceChat.Modules.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CustomerServiceChat.Sql.Identity;

internal sealed class PortalSessions(SupportDbContext db, IPasswordHasher<ApplicationUser> hasher,
    ILookupNormalizer normalizer, TimeProvider clock, ISessionValidator validator) : IPortalSessions
{
    private static readonly LockoutOptions Lockout = new();

    public async Task<LoginGrant?> LoginAsync(string email, string password, bool staffPortal,
        CancellationToken cancellationToken)
    {
        if (!AccountPolicy.ValidEmail(email)) return null;
        var normalized = normalizer.NormalizeEmail(email.Trim());
        if (string.IsNullOrWhiteSpace(db.Database.GetConnectionString())) throw new SessionStoreUnavailableException();

        // Serialise failed-attempt increments, reset and session creation against this account only.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var user = await db.Users.FromSql($"""
            SELECT * FROM [support].[ApplicationUser] WITH (UPDLOCK)
            WHERE [NormalizedEmail] = {normalized}
            """).SingleOrDefaultAsync(cancellationToken);

        if (user?.PasswordHash == null)
        {
            // The Identity hasher performs comparable password work for unknown addresses.
            _ = hasher.HashPassword(null!, password);
            return null;
        }

        var check = hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        var now = clock.GetUtcNow();
        if (user.AccountState != AccountState.Active || user.LockoutEnd > now ||
            string.IsNullOrWhiteSpace(user.SecurityStamp)) return null;

        if (check == PasswordVerificationResult.Failed)
        {
            if (++user.AccessFailedCount >= Lockout.MaxFailedAccessAttempts)
            {
                user.LockoutEnd = now + Lockout.DefaultLockoutTimeSpan;
                user.AccessFailedCount = 0;
            }
            user.ConcurrencyStamp = Guid.NewGuid().ToString("N");
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        if (!SessionPolicy.MatchesPortal(user.BusinessRole, staffPortal)) return null;
        if (check == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = hasher.HashPassword(user, password);
        user.AccessFailedCount = 0;
        user.LockoutEnd = null;
        user.ConcurrencyStamp = Guid.NewGuid().ToString("N");

        // The cookie handler serialises its clock to whole UTC seconds. Round down, never up.
        var issued = DateTimeOffset.FromUnixTimeSeconds(now.ToUnixTimeSeconds()).UtcDateTime;
        var session = new UserSession
        {
            SessionId = Guid.NewGuid(), UserId = user.Id, IssuedAt = issued, LastActivityAt = issued,
            ExpiresAt = SessionPolicy.AbsoluteEnd(user.BusinessRole, issued)
        };
        db.Sessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var ticket = new SessionTicket(user.Id, session.SessionId, user.BusinessRole,
            user.SecurityStamp, SessionPolicy.TicketEnd(issued));
        return new LoginGrant(ticket, new SessionView(user.Id, user.BusinessRole,
            user.FirstName + " " + user.LastName, ticket.TicketExpiresAt, session.ExpiresAt,
            SessionPolicy.IdleEnd(user.BusinessRole, issued)));
    }

    public async Task<bool> RevokeAsync(SessionTicket ticket, CancellationToken cancellationToken)
    {
        if (await validator.ValidateAsync(ticket, cancellationToken) == null) return false;
        var now = clock.GetUtcNow().UtcDateTime;
        return await db.Sessions.Where(s => s.UserId == ticket.UserId && s.SessionId == ticket.SessionId &&
                s.RevokedAt == null && s.ExpiresAt > now)
            .ExecuteUpdateAsync(update => update.SetProperty(s => s.RevokedAt, now), cancellationToken) == 1;
    }
}
