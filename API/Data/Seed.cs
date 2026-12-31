using System.Text;
using System.Text.Json;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class Seed
{
    public static async Task SeedUsers(UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager, DevelopmentSeed seed)
    {
        if (await userManager.Users.AnyAsync()) return;

        var userData = await File.ReadAllTextAsync("Data/UserSeedData.json");
       
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        var users = JsonSerializer.Deserialize<List<AppUser>>(userData,options);

        if (users == null) return;

        var roles = new List<AppRole>
        {
            new() {Name = "Member"},
            new() {Name = "Admin"},
            new() {Name = "Moderator"},
        };

        foreach (var role in roles)
        {
            await roleManager.CreateAsync(role);
        }

        foreach (var user in users)
        {
            user.UserName = user.UserName!.ToLower();
            if (!(await userManager.CreateAsync(user, seed.MemberPassword)).Succeeded)
                throw new InvalidOperationException("Could not create a development member.");
            await userManager.AddToRoleAsync(user, "Member");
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
        if (!(await userManager.CreateAsync(admin, seed.AdminPassword)).Succeeded)
            throw new InvalidOperationException("Could not create the development administrator.");
        await userManager.AddToRolesAsync(admin, ["Admin", "Moderator"]);
    }
}