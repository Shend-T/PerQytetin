using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Shared;
namespace PerQytetin.Api.Business.Engagement.Contracts;

public interface IReportCatalog
{
    Task<bool> IsPublicAsync(int reportId, CancellationToken ct);

    Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct);

    Task<ReportSnapshot?> FindReportAsync(int reportId, CancellationToken ct);

    Task SetStatusAsync(int reportId, ReportStatus status, CancellationToken ct);

    Task<PagedResponse<ReportSummary>> GetReportsByStatusAsync(
        IReadOnlyCollection<ReportStatus> statuses,
        int? categoryId,
        int page,
        int pageSize,
        CancellationToken ct
    );
}

public record CategoryCount(int CategoryId, string CategoryName, int Count);

public record ReportSnapshot(int Id, string ReferenceCode, ReportStatus Status);

public record ReportSummary(
    int Id,
    string ReferenceCode,
    string Title,
    string CategoryName,
    ReportStatus Status,
    DateTime CreatedAt
);
