using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Data.Operations.Seeders;

public static class DemoReportSeeder
{
    // E gjeneruar perkohsisht, pasi me duhet per testimin e Endpoints te Assignment class
    private static readonly Report[] Reports =
    [
        new()
        {
            ReferenceCode = "PQ-DEV-0001",
            Title = "Damaged street lighting",
            Description = "Several street lights are not functioning.",
            Latitude = 42.6629m,
            Longitude = 21.1655m,
            Status = ReportStatus.InReview,
        },
        new()
        {
            ReferenceCode = "PQ-DEV-0002",
            Title = "Damaged pavement",
            Description = "The pavement is damaged and difficult for pedestrians to use.",
            Latitude = 42.6635m,
            Longitude = 21.1640m,
            Status = ReportStatus.InReview,
        },
        new()
        {
            ReferenceCode = "PQ-DEV-0003",
            Title = "Illegal waste disposal",
            Description = "Waste has been dumped in a public area.",
            Latitude = 42.6610m,
            Longitude = 21.1670m,
            Status = ReportStatus.InReview,
        },
    ];

    public static async Task SeedAsync(
        AppDbContext context,
        UserManager<ApplicationUser> userManager
    )
    {
        var citizen = (await userManager.GetUsersInRoleAsync("Citizen")).FirstOrDefault();

        var category = await context.Categories.FirstOrDefaultAsync(c => c.IsActive);

        if (citizen is null)
            throw new InvalidOperationException("No Citizen user found.");

        if (category is null)
            throw new InvalidOperationException("No active Category found.");

        foreach (var report in Reports)
        {
            var exists = await context.Reports.AnyAsync(r =>
                r.ReferenceCode == report.ReferenceCode
            );

            if (exists)
                continue;

            report.CitizenId = citizen.Id;
            report.CategoryId = category.Id;

            context.Reports.Add(report);
        }

        await context.SaveChangesAsync();
    }
}
