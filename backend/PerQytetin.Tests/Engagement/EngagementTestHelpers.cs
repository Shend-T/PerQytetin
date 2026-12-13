using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.DTOs.Shared;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Shared;

namespace PerQytetin.Tests.Engagement;

internal static class TestDb
{
    public static AppDbContext Create(string? name = null) =>
        new(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(name ?? Guid.NewGuid().ToString())
                .Options
        );
}

internal static class TestEvents
{
    public static ReportStatusChanged StatusChanged(
        int reportId,
        int authorId,
        ReportStatus from = ReportStatus.Assigned,
        ReportStatus to = ReportStatus.InProgress,
        string? publicNote = null
    ) => new(reportId, $"PQ-{reportId:0000}", from, to, authorId, DateTime.UtcNow, publicNote);

    public static ReportSubmitted Submitted(int reportId, int citizenId) =>
        new(reportId, $"PQ-{reportId:0000}", citizenId, CategoryId: 1, DateTime.UtcNow);
}

internal sealed class FakeReportCatalog : IReportCatalog
{
    public HashSet<int> PublicReportIds { get; } = new();
    public List<CategoryCount> Categories { get; } = new();

    public Task<bool> IsPublicAsync(int reportId, CancellationToken ct) =>
        Task.FromResult(PublicReportIds.Contains(reportId));

    public Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<CategoryCount>>(Categories);

    public Task<ReportSnapshot?> FindReportAsync(int reportId, CancellationToken ct) =>
        Task.FromResult<ReportSnapshot?>(null);

    public Task SetStatusAsync(int reportId, ReportStatus status, CancellationToken ct) =>
        Task.CompletedTask;

    public Task<PagedResponse<ReportSummary>> GetReportsByStatusAsync(
        IReadOnlyCollection<ReportStatus> statuses,
        int? categoryId,
        int page,
        int pageSize,
        CancellationToken ct
    ) => Task.FromResult(new PagedResponse<ReportSummary>(Array.Empty<ReportSummary>(), page, pageSize, 0));
}

internal sealed class FakeOperationsMetrics : IOperationsMetrics
{
    public Dictionary<ReportStatus, int> Counts { get; } = new();
    public TimeSpan? AverageResolution { get; set; }

    public Task<IReadOnlyDictionary<ReportStatus, int>> GetCountsByStatusAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyDictionary<ReportStatus, int>>(Counts);

    public Task<TimeSpan?> GetAverageResolutionTimeAsync(CancellationToken ct = default) =>
        Task.FromResult(AverageResolution);
}
