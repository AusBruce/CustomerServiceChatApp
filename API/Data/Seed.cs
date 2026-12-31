using System.Text.Json;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

// Only fixed, non-sensitive diagnostics may cross the startup boundary.
internal sealed class SeedFailure(string message) : Exception(message);

public class Seed
{
    public static async Task SeedUsers(UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager, DevelopmentSeed seed)
    {
        // A non-empty store may contain unrelated accounts or a previous partial attempt.
        if (await userManager.Users.AnyAsync())
            throw new SeedFailure("Development seeding requires an empty user store.");

        var userData = await File.ReadAllTextAsync("Data/UserSeedData.json");
       
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        var users = JsonSerializer.Deserialize<List<AppUser>>(userData,options);

        if (users is not { Count: > 0 })
            throw new SeedFailure("Development member fixtures are missing.");

        foreach (var name in new[] { "Member", "Admin", "Moderator" })
        {
            var role = await roleManager.FindByNameAsync(name);
            if (role is null)
            {
                Require(await roleManager.CreateAsync(new AppRole { Name = name }),
                    "Development role creation failed.");
            }
            else if (role.Name != name || role.NormalizedName != name.ToUpperInvariant()
                     || (await roleManager.GetClaimsAsync(role)).Count != 0)
            {
                throw new SeedFailure("Unexpected development role configuration.");
            }
        }

        foreach (var user in users)
        {
            user.UserName = user.UserName!.ToLower();
            Require(await userManager.CreateAsync(user, seed.MemberPassword),
                "Development member creation failed.");
            Require(await userManager.AddToRoleAsync(user, "Member"),
                "Development member role assignment failed.");
        }

        if (seed.AdminPassword is null) return;

        var admin = new AppUser
        {
            UserName = "admin",
            KnownAs = "Admin",
            Gender = "",
            City = "",
            Country = ""
        };
        Require(await userManager.CreateAsync(admin, seed.AdminPassword),
            "Development administrator creation failed.");
        Require(await userManager.AddToRolesAsync(admin, ["Admin", "Moderator"]),
            "Development administrator role assignment failed.");
    }

    private static void Require(IdentityResult result, string failure)
    {
        if (!result.Succeeded) throw new SeedFailure(failure);
    }
}
