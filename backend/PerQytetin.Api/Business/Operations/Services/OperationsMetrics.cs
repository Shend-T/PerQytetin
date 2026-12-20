using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Operations.Services;

public class OperationsMetrics : IOperationsMetrics
{
    private readonly AppDbContext _db;

    public OperationsMetrics(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyDictionary<ReportStatus, int>> GetCountsByStatusAsync(
        CancellationToken ct
    )
    {
        return await _db
            .Reports.AsNoTracking()
            .GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, ct);
    }

    public async Task<TimeSpan?> GetAverageResolutionTimeAsync(CancellationToken ct)
    {
        var resolved = await (
            from change in _db.StatusChanges.AsNoTracking()
            where change.ToStatus == ReportStatus.Resolved
            join report in _db.Reports.AsNoTracking() on change.ReportId equals report.Id
            select new { report.CreatedAt, change.ChangedAt }
        ).ToListAsync(ct);

        if (resolved.Count == 0)
            return null;

        var averageTicks = resolved.Average(r => (r.ChangedAt - r.CreatedAt).Ticks);

        return TimeSpan.FromTicks((long)averageTicks);
    }
}
