using CustomerServiceChat.Modules.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerServiceChat.Sql.Identity;

public static class ProvisioningRegistration
{
    public static IServiceCollection AddAccountProvisioning(this IServiceCollection services)
    {
        services.AddSingleton<ILookupNormalizer, UpperInvariantLookupNormalizer>();
        services.AddScoped<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();
        services.AddScoped<AccountProvisioning>();
        return services.AddScoped<ICustomerRegistration, CustomerRegistration>();
    }
}

internal sealed class AccountProvisioning(ILookupNormalizer normalizer, IPasswordHasher<ApplicationUser> hasher,
    TimeProvider time)
{
    internal ApplicationUser NewUser(string first, string last, string email, string password, BusinessRole role)
    {
        if (!AccountPolicy.ValidName(first) || !AccountPolicy.ValidName(last) ||
            !AccountPolicy.ValidEmail(email) || !AccountPolicy.ValidPassword(password))
            throw new ArgumentException("Invalid account fields.");

        string address = email.Trim();
        var normalized = normalizer.NormalizeEmail(address);
        var account = new ApplicationUser
        {
            FirstName = first.Trim(), LastName = last.Trim(), Email = address, UserName = address,
            NormalizedEmail = normalized, NormalizedUserName = normalized, BusinessRole = role,
            AccountState = AccountState.Active, CreatedAt = time.GetUtcNow().UtcDateTime,
            SecurityStamp = Guid.NewGuid().ToString("N"), LockoutEnabled = true
        };
        account.PasswordHash = hasher.HashPassword(account, password);
        return account;
    }
}
