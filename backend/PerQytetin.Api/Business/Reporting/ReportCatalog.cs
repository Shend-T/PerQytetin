using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Reporting;

public class ReportCatalog : IReportCatalog
{
    private readonly AppDbContext _db;

    public ReportCatalog(AppDbContext db)
    {
        _db = db;
    }

    public Task<bool> IsPublicAsync(int reportId, CancellationToken ct = default) =>
        _db.Reports.AsNoTracking().AnyAsync(
            report => report.Id == reportId && report.Status != ReportStatus.Rejected,
            ct
        );

    public async Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct = default) =>
        await _db.Categories.AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .ThenBy(category => category.Id)
            .Select(category => new CategoryCount(
                category.Id,
                category.Name,
                category.Reports.Count()
            ))
            .ToListAsync(ct);
}
