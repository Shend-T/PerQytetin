using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Engagement.Contracts;

public interface IOperationsMetrics
{
    Task<IReadOnlyDictionary<ReportStatus, int>> GetCountsByStatusAsync(CancellationToken ct = default);

    // null kur ende nuk ka raporte të zgjidhura.
    Task<TimeSpan?> GetAverageResolutionTimeAsync(CancellationToken ct = default);
}
