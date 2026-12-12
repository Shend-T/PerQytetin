using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Reporting;
using PerQytetin.Api.DTOs.Shared;

namespace PerQytetin.Api.Business.Reporting;

public interface IReportFacade : IReportCatalog
{
    Task<SubmitReportResult> SubmitReportAsync(
        SubmitReportRequest request,
        int citizenId,
        IFormFile photo,
        CancellationToken cancellationToken = default
    );

    Task<PagedResponse<ReportListItem>> GetPublicReportsAsync(
        int? categoryId,
        ReportStatus? status,
        int page,
        CancellationToken cancellationToken = default
    );

    Task<ReportDetailsResponse> GetReportDetailsAsync(
        string referenceCode,
        int? currentUserId,
        CancellationToken cancellationToken = default
    );

    Task<PagedResponse<ReportListItem>> GetMyReportsAsync(
        int citizenId,
        int page,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<CategoryResponse>> GetActiveCategoriesAsync(
        CancellationToken cancellationToken = default
    );
}
