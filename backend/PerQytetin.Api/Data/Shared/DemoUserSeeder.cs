using Microsoft.AspNetCore.Identity;

namespace PerQytetin.Api.Data.Shared;

public static class DemoUserSeeder
{
    private static readonly (string Email, string FullName, string Role)[] DemoUsers =
    [
        // te gjeneruara me AI
        ("citizen@perqytetin.test", "Demo Citizen", AppRoles.Citizen),
        ("citizen2@perqytetin.test", "Second Demo Citizen", AppRoles.Citizen),
        ("citizen3@perqytetin.test", "Third Demo Citizen", AppRoles.Citizen),
        ("citizen4@perqytetin.test", "Fourth Demo Citizen", AppRoles.Citizen),
        ("staff@perqytetin.test", "Demo Staff", AppRoles.Staff),
        ("staff2@perqytetin.test", "Second Demo Staff", AppRoles.Staff),
        ("staff3@perqytetin.test", "Third Demo Staff", AppRoles.Staff),
        ("staff4@perqytetin.test", "Fourth Demo Staff", AppRoles.Staff),
        ("admin@perqytetin.test", "Demo Admin", AppRoles.Admin),
        ("admin2@perqytetin.test", "Second Demo Admin", AppRoles.Admin),
        ("admin3@perqytetin.test", "Third Demo Admin", AppRoles.Admin),
        ("admin4@perqytetin.test", "Fourth Demo Admin", AppRoles.Admin),
    ];

    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger logger
    )
    {
        var password = configuration["Seed:DemoPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:DemoPassword is not set; demo accounts were not created.");
            return;
        }

        foreach (var (email, fullName, role) in DemoUsers)
        {
            if (await userManager.FindByEmailAsync(email) is not null)
            {
                continue;
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
            };

            var created = await userManager.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                logger.LogWarning(
                    "Could not create demo user {Email}: {Errors}",
                    email,
                    string.Join("; ", created.Errors.Select(e => e.Description))
                );
                continue;
            }

            await userManager.AddToRoleAsync(user, role);
        }
    }
}
