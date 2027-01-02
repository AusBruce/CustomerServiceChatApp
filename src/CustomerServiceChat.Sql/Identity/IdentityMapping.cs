using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CustomerServiceChat.Sql.Identity;

internal static class IdentityMapping
{
    internal static void Configure(ModelBuilder model)
    {
        var user = model.Entity<ApplicationUser>();
        user.ToTable("ApplicationUser", table =>
        {
            table.HasCheckConstraint("CK_User_BusinessRole", "[BusinessRole] IN (1,2,3)");
            table.HasCheckConstraint("CK_User_AccountState", "[AccountState] IN (1,2,3)");
            table.HasCheckConstraint("CK_User_Names", "LEN([FirstName]) > 0 AND LEN([LastName]) > 0");
            table.HasCheckConstraint("CK_User_EmailIdentity", """
                LEN([Email]) > 0 AND LEN([NormalizedEmail]) > 0 AND
                DATALENGTH([Email]) = DATALENGTH([UserName]) AND
                [Email] COLLATE Latin1_General_100_BIN2 = [UserName] AND
                DATALENGTH([NormalizedEmail]) = DATALENGTH([NormalizedUserName]) AND
                [NormalizedEmail] COLLATE Latin1_General_100_BIN2 = [NormalizedUserName]
                """);
        });
        user.Property(u => u.Id).HasColumnName("UserId");
        user.Property(u => u.FirstName).HasMaxLength(256);
        user.Property(u => u.LastName).HasMaxLength(256);
        user.Property(u => u.Email).IsRequired().HasMaxLength(256);
        user.Property(u => u.NormalizedEmail).IsRequired().HasMaxLength(256);
        user.Property(u => u.UserName).IsRequired().HasMaxLength(256);
        user.Property(u => u.NormalizedUserName).IsRequired().HasMaxLength(256);
        user.HasIndex(u => u.NormalizedEmail).IsUnique();
        user.HasIndex(u => u.NormalizedUserName).IsUnique();
        user.HasAlternateKey(u => new { u.Id, u.BusinessRole });
        user.HasIndex(u => new { u.BusinessRole, u.AccountState, u.LastName, u.FirstName, u.Id });

        model.Entity<IdentityUserClaim<int>>().ToTable("UserClaim").Property(c => c.Id).HasColumnName("ClaimId");
        var login = model.Entity<IdentityUserLogin<int>>().ToTable("UserLogin");
        login.Property(l => l.LoginProvider).HasMaxLength(128);
        login.Property(l => l.ProviderKey).HasMaxLength(128);
        var token = model.Entity<IdentityUserToken<int>>().ToTable("UserToken");
        token.Property(t => t.LoginProvider).HasMaxLength(128);
        token.Property(t => t.Name).HasMaxLength(128);

        var session = model.Entity<UserSession>();
        session.ToTable("UserSession", table => table.HasCheckConstraint("CK_Session_Times",
            "[IssuedAt] <= [LastActivityAt] AND [LastActivityAt] < [ExpiresAt] " +
            "AND ([RevokedAt] IS NULL OR [RevokedAt] >= [IssuedAt])"));
        session.HasKey(s => s.SessionId);
        session.Property(s => s.SessionId).ValueGeneratedNever();
        session.Property(s => s.Version).IsRowVersion();
        session.HasOne<ApplicationUser>().WithMany().HasForeignKey(s => s.UserId);
        session.HasIndex(s => new { s.UserId, s.RevokedAt, s.ExpiresAt });
    }
}
