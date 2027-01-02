using CustomerServiceChat.Modules.Identity;
using Microsoft.EntityFrameworkCore;

namespace CustomerServiceChat.Sql.Identity;

internal sealed class SessionValidator(SupportDbContext db, TimeProvider clock) : ISessionValidator
{
    public async Task<SessionView?> ValidateAsync(SessionTicket ticket, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(db.Database.GetConnectionString())) throw new SessionStoreUnavailableException();
        var row = await (from session in db.Sessions.AsNoTracking()
                         join user in db.Users on session.UserId equals user.Id
                         where session.SessionId == ticket.SessionId && session.UserId == ticket.UserId
                               && session.RevokedAt == null && user.AccountState == AccountState.Active
                               && user.BusinessRole == ticket.Role
                         select new
                         {
                             session.IssuedAt, session.LastActivityAt, session.ExpiresAt,
                             user.SecurityStamp, user.FirstName, user.LastName
                         }).SingleOrDefaultAsync(cancellationToken);

        if (row == null || string.IsNullOrWhiteSpace(row.SecurityStamp) || row.SecurityStamp != ticket.SecurityStamp)
            return null;

        // The database may shorten a lifetime, never extend the approved maximum.
        var now = clock.GetUtcNow().UtcDateTime;
        var idle = SessionPolicy.IdleEnd(ticket.Role, row.LastActivityAt);
        var maximum = SessionPolicy.AbsoluteEnd(ticket.Role, row.IssuedAt);
        var absolute = row.ExpiresAt < maximum ? row.ExpiresAt : maximum;
        if (!SessionPolicy.IsLive(ticket.Role, row.IssuedAt, row.LastActivityAt, row.ExpiresAt, now) ||
            ticket.TicketExpiresAt > SessionPolicy.TicketEnd(row.IssuedAt) || now >= ticket.TicketExpiresAt)
            return null;

        return new SessionView(ticket.UserId, ticket.Role, row.FirstName + " " + row.LastName,
            ticket.TicketExpiresAt, absolute, idle);
    }
}
