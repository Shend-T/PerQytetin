using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Data.Operations.Seeders;

public static class WorkNoteSeeder
{
    private sealed record SeedNote(
        string ReportCode,
        string AuthorEmail,
        string Body,
        int MinutesAgo
    );

    private static readonly SeedNote[] Notes =
    [
        new("PQ-DEV-0001", "staff@perqytetin.test", "Vizitova vendin, jo diqka me urgjence.", 120),
        new("PQ-DEV-0001", "staff@perqytetin.test", "Na duhet nje ekip per javen tjeter.", 60),
        new("PQ-DEV-0002", "staff2@perqytetin.test", "Duhet shkuar ketu.", 30),
    ];

    public static async Task SeedAsync(
        AppDbContext context,
        UserManager<ApplicationUser> userManager
    )
    {
        foreach (var seed in Notes)
        {
            var report = await context.Reports.FirstOrDefaultAsync(r =>
                r.ReferenceCode == seed.ReportCode
            );
            var author = await userManager.FindByEmailAsync(seed.AuthorEmail);

            if (report is null || author is null)
                continue;

            var exists = await context.WorkNotes.AnyAsync(n =>
                n.ReportId == report.Id && n.AuthorId == author.Id && n.Body == seed.Body
            );

            if (exists)
                continue;

            context.WorkNotes.Add(
                new WorkNote
                {
                    ReportId = report.Id,
                    AuthorId = author.Id,
                    Body = seed.Body,
                    IsInternal = true,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-seed.MinutesAgo),
                }
            );
        }

        await context.SaveChangesAsync();
    }
}
