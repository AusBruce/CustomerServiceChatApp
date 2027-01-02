using CustomerServiceChat.Modules.Identity;
using Microsoft.EntityFrameworkCore;

namespace CustomerServiceChat.Sql.Identity;

internal sealed class CustomerRegistration(SupportDbContext db, AccountProvisioning accounts) : ICustomerRegistration
{
    public async Task RegisterAsync(string first, string last, string email, string password,
        CancellationToken cancellation)
    {
        // Pay for exactly one Identity hash before touching the database on every valid request.
        var user = accounts.NewUser(first, last, email, password, BusinessRole.Customer);
        // One atomic statement. The update range lock covers even a missing email, so a second
        // writer waits, then skips the insert. Other database failures must propagate.
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO [support].[ApplicationUser]
                ([FirstName],[LastName],[Email],[NormalizedEmail],[UserName],[NormalizedUserName],
                 [BusinessRole],[AccountState],[CreatedAt],[PasswordHash],[SecurityStamp],[ConcurrencyStamp],
                 [EmailConfirmed],[PhoneNumberConfirmed],[TwoFactorEnabled],[LockoutEnabled],[AccessFailedCount])
            SELECT {user.FirstName},{user.LastName},{user.Email},{user.NormalizedEmail},
                   {user.UserName},{user.NormalizedUserName},{(byte)user.BusinessRole},{(byte)user.AccountState},
                   {user.CreatedAt},{user.PasswordHash},{user.SecurityStamp},{user.ConcurrencyStamp},
                   0,0,0,1,0
            WHERE NOT EXISTS (
                SELECT 1 FROM [support].[ApplicationUser] WITH (UPDLOCK, HOLDLOCK, INDEX(EmailIndex))
                WHERE [NormalizedEmail] = {user.NormalizedEmail}
            )
            """, cancellation);
    }
}
