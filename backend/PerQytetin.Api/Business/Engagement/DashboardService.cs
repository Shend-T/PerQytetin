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

    /// <summary>
    /// ENG-11, ENG-12, ENG-13 (SAD 4.3). Thirrjet bëhen njëra pas tjetrës, sepse ofruesit
    /// mund ta ndajnë të njëjtin AppDbContext, i cili nuk lejon thirrje paralele.
    /// </summary>
    public async Task<DashboardDto> BuildDashboardAsync(CancellationToken ct = default)
    {
        var byStatus = await _operationsMetrics.GetCountsByStatusAsync(ct);
        var byCategory = await _reportCatalog.GetCountsByCategoryAsync(ct);
        var averageResolution = await _operationsMetrics.GetAverageResolutionTimeAsync(ct);

        // ENG-11: statuset pa raporte shfaqen me 0, nuk fshihen.
        var allStatuses = Enum.GetValues<ReportStatus>()
            .ToDictionary(s => s, s => byStatus.TryGetValue(s, out var count) ? count : 0);

        // ENG-12: renditja nga numri më i madh.
        var categories = byCategory
            .OrderByDescending(c => c.Count)
            .ThenBy(c => c.CategoryName)
            .ToList();

        return new DashboardDto(allStatuses, categories, averageResolution);
    }
}
