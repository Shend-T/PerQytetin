using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.DTOs.Shared;

namespace PerQytetin.Api.Business.Reporting;

public class ReportCatalog : IReportCatalog
{
    private readonly AppDbContext _db;

    public ReportCatalog(AppDbContext db)
    {
        _db = db;
    }

    public Task<bool> IsPublicAsync(int reportId, CancellationToken ct) =>
        _db.Reports.AsNoTracking().AnyAsync(
            report => report.Id == reportId && report.Status != ReportStatus.Rejected,
            ct
        );

    public async Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct) =>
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
        public Task<ReportSnapshot?> FindReportAsync(int reportId, CancellationToken ct) =>
        _db.Reports.AsNoTracking()
            .Where(r => r.Id == reportId)
            .Select(r => new ReportSnapshot(r.Id, r.ReferenceCode, r.Status))
            .FirstOrDefaultAsync(ct);

    public async Task SetStatusAsync(int reportId, ReportStatus status, CancellationToken ct)
    {
        var report =
            await _db.Reports.FirstOrDefaultAsync(r => r.Id == reportId, ct)
            ?? throw new NotFoundException("Raporti nuk u gjet.");

        report.Status = status;
    }

    public async Task<PagedResponse<ReportSummary>> GetReportsByStatusAsync(
        IReadOnlyCollection<ReportStatus> statuses,
        int? categoryId,
        int page,
        int pageSize,
        CancellationToken ct
    )
    {
        var query = _db.Reports.AsNoTracking().Where(r => statuses.Contains(r.Status));

        if (categoryId is not null)
            query = query.Where(r => r.CategoryId == categoryId.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(r => r.CreatedAt)
            .ThenBy(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ReportSummary(
                r.Id, r.ReferenceCode, r.Title, r.Category.Name,
                r.Status, r.Latitude, r.Longitude, r.CreatedAt))
            .ToListAsync(ct);

        return new PagedResponse<ReportSummary>(items, page, pageSize, totalCount);
    }
}
