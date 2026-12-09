using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Engagement.Contracts;

// Të përkohshme: hedhin gabim deri sa Raportimi dhe Shqyrtimi të regjistrojnë implementimet e tyre.
public sealed class PendingReportCatalog : IReportCatalog
{
    private const string Message =
        "IReportCatalog ende nuk është implementuar nga moduli Raportimi & Publikimi.";

    public Task<bool> IsPublicAsync(int reportId, CancellationToken ct = default) =>
        throw new NotImplementedException(Message);

    public Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct = default) =>
        throw new NotImplementedException(Message);
}

public sealed class PendingOperationsMetrics : IOperationsMetrics
{
    private const string Message =
        "IOperationsMetrics ende nuk është implementuar nga moduli Shqyrtimi & Zgjidhja.";

    public Task<IReadOnlyDictionary<ReportStatus, int>> GetCountsByStatusAsync(
        CancellationToken ct = default
    ) => throw new NotImplementedException(Message);

    public Task<TimeSpan?> GetAverageResolutionTimeAsync(CancellationToken ct = default) =>
        throw new NotImplementedException(Message);
}
