using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Engagement.Contracts;

/// <summary>
/// Ndërfaqe e kërkuar nga Abonimet & Agregimi; e implementon Shqyrtimi & Zgjidhja.
/// SAD 5.3.6.
/// </summary>
public interface IOperationsMetrics
{
    Task<IReadOnlyDictionary<ReportStatus, int>> GetCountsByStatusAsync(CancellationToken ct = default);

    /// <returns>null kur ende nuk ka asnjë raport me status Resolved.</returns>
    Task<TimeSpan?> GetAverageResolutionTimeAsync(CancellationToken ct = default);
}
