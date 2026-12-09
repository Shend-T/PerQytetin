namespace PerQytetin.Api.Business.Engagement.Contracts;

public interface IReportCatalog
{
    Task<bool> IsPublicAsync(int reportId, CancellationToken ct = default);

    Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct = default);
}

public record CategoryCount(int CategoryId, string CategoryName, int Count);
