using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Reporting;
using PerQytetin.Api.DTOs.Shared;

namespace PerQytetin.Api.Business.Reporting;

public class ReportFacade : IReportFacade
{
    private readonly ReportService _reportService;
    private readonly ReportCatalog _reportCatalog;

    public ReportFacade(ReportService reportService, ReportCatalog reportCatalog)
    {
        _reportService = reportService;
        _reportCatalog = reportCatalog;
    }

    public Task<SubmitReportResult> SubmitReportAsync(
        SubmitReportRequest request,
        int citizenId,
        IFormFile photo,
        CancellationToken cancellationToken = default
    ) => _reportService.SubmitReportAsync(request, citizenId, photo, cancellationToken);

    public Task<PagedResponse<ReportListItem>> GetPublicReportsAsync(
        int? categoryId,
        ReportStatus? status,
        int page,
        CancellationToken cancellationToken = default
    ) => _reportService.GetPublicReportsAsync(categoryId, status, page, cancellationToken);

    public Task<ReportDetailsResponse> GetReportDetailsAsync(
        string referenceCode,
        int? currentUserId,
        CancellationToken cancellationToken = default
    ) => _reportService.GetReportDetailsAsync(referenceCode, currentUserId, cancellationToken);

    public Task<PagedResponse<ReportListItem>> GetMyReportsAsync(
        int citizenId,
        int page,
        CancellationToken cancellationToken = default
    ) => _reportService.GetMyReportsAsync(citizenId, page, cancellationToken);

    public Task<IReadOnlyList<CategoryResponse>> GetActiveCategoriesAsync(
        CancellationToken cancellationToken = default
    ) => _reportService.GetActiveCategoriesAsync(cancellationToken);

    public Task<bool> IsPublicAsync(int reportId, CancellationToken ct = default) =>
        _reportCatalog.IsPublicAsync(reportId, ct);

    public Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct = default) =>
        _reportCatalog.GetCountsByCategoryAsync(ct);
    public Task<ReportSnapshot?> FindReportAsync(int reportId, CancellationToken ct) =>
        _reportCatalog.FindReportAsync(reportId, ct);

    public Task SetStatusAsync(int reportId, ReportStatus status, CancellationToken ct) =>
        _reportCatalog.SetStatusAsync(reportId, status, ct);

    public Task<PagedResponse<ReportSummary>> GetReportsByStatusAsync(
        IReadOnlyCollection<ReportStatus> statuses, int? categoryId, int page, int pageSize,
        CancellationToken ct
    ) => _reportCatalog.GetReportsByStatusAsync(statuses, categoryId, page, pageSize, ct);
}
