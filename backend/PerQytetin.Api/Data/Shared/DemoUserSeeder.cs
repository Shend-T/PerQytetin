using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PerQytetin.Api.Data.Shared;

public static class DemoUserSeeder
{
    private static readonly (
        string Email,
        string FullName,
        string Role,
        string? DepartmentName
    )[] DemoUsers =
    [
        // te gjeneruara me AI
        ("citizen@perqytetin.test", "Demo Citizen", AppRoles.Citizen, null),
        ("citizen2@perqytetin.test", "Second Demo Citizen", AppRoles.Citizen, null),
        ("citizen3@perqytetin.test", "Third Demo Citizen", AppRoles.Citizen, null),
        ("citizen4@perqytetin.test", "Fourth Demo Citizen", AppRoles.Citizen, null),
        (
            "staff@perqytetin.test",
            "Demo Staff",
            AppRoles.Staff,
            "Drejtoria e Urbanizmit, Ndërtimit dhe Mbrojtjes së Mjedisit"
        ),
        (
            "staff2@perqytetin.test",
            "Second Demo Staff",
            AppRoles.Staff,
            "Drejtoria e Shërbimeve Publike"
        ),
        ("staff3@perqytetin.test", "Third Demo Staff", AppRoles.Staff, "Drejtoria e Inspeksionit"),
        ("staff4@perqytetin.test", "Fourth Demo Staff", AppRoles.Staff, "Drejtoria e Parqeve"),
        ("admin@perqytetin.test", "Demo Admin", AppRoles.Admin, null),
        ("admin2@perqytetin.test", "Second Demo Admin", AppRoles.Admin, null),
        ("admin3@perqytetin.test", "Third Demo Admin", AppRoles.Admin, null),
        ("admin4@perqytetin.test", "Fourth Demo Admin", AppRoles.Admin, null),
    ];

    public static async Task SeedAsync(
        AppDbContext context,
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

        foreach (var (email, fullName, role, departmentName) in DemoUsers)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (departmentName is not null)
            {
                var department = await context.Departments.FirstOrDefaultAsync(d =>
                    d.Name == departmentName && d.Municipality == "Prishtina"
                );

                if (department is null)
                {
                    logger.LogWarning(
                        "Department {Department} not found for demo user {Email}.",
                        departmentName,
                        email
                    );
                    continue;
                }

                if (user is null)
                {
                    user = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        EmailConfirmed = true,
                        FullName = fullName,
                        DepartmentId = department.Id,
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
                }
                else if (user.DepartmentId != department.Id)
                {
                    user.DepartmentId = department.Id;

                    var updated = await userManager.UpdateAsync(user);

                    if (!updated.Succeeded)
                    {
                        logger.LogWarning(
                            "Could not update department for {Email}: {Errors}",
                            email,
                            string.Join("; ", updated.Errors.Select(e => e.Description))
                        );
                        continue;
                    }
                }
            }
            else if (user is null)
            {
                user = new ApplicationUser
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
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                var roleResult = await userManager.AddToRoleAsync(user, role);

                if (!roleResult.Succeeded)
                {
                    logger.LogWarning(
                        "Could not assign role {Role} to {Email}: {Errors}",
                        role,
                        email,
                        string.Join("; ", roleResult.Errors.Select(e => e.Description))
                    );
                }
            }
        }
    }
}
