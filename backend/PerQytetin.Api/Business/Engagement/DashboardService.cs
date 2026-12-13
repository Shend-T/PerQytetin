using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Engagement;

public class DashboardService
{
    private readonly IOperationsMetrics _operationsMetrics;
    private readonly IReportCatalog _reportCatalog;

    public DashboardService(IOperationsMetrics operationsMetrics, IReportCatalog reportCatalog)
    {
        _operationsMetrics = operationsMetrics;
        _reportCatalog = reportCatalog;
    }

    public async Task<DashboardDto> BuildDashboardAsync(CancellationToken ct = default)
    {
        // Njëra pas tjetrës: DbContext nuk lejon thirrje paralele.
        var byStatus = await _operationsMetrics.GetCountsByStatusAsync(ct);
        var byCategory = await _reportCatalog.GetCountsByCategoryAsync(ct);
        var averageResolution = await _operationsMetrics.GetAverageResolutionTimeAsync(ct);

        var allStatuses = Enum.GetValues<ReportStatus>()
            .ToDictionary(s => s, s => byStatus.TryGetValue(s, out var count) ? count : 0);

        var categories = byCategory
            .OrderByDescending(c => c.Count)
            .ThenBy(c => c.CategoryName)
            .ToList();

        return new DashboardDto(allStatuses, categories, averageResolution);
    }
}
