using Microsoft.AspNetCore.Identity;

namespace PerQytetin.Api.Data.Shared;

public class RoleSeeder
{
    public static async Task SeedAsync(
        RoleManager<IdentityRole<int>> roleManager)
    {
        string[] roles =
        {
            AppRoles.Citizen,
            AppRoles.Staff,
            AppRoles.Admin
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<int>(role));
            }
        }
    }
}