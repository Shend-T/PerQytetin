namespace PerQytetin.Api.Business.Engagement.Contracts;

/// <summary>
/// Ndërfaqe e kërkuar nga Abonimet & Agregimi; e implementon Raportimi & Publikimi.
/// SAD 5.3.6.
/// </summary>
public interface IReportCatalog
{
    Task<bool> IsPublicAsync(int reportId, CancellationToken ct = default);

    Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct = default);
}

public record CategoryCount(int CategoryId, string CategoryName, int Count);
