using PerQytetin.Api.Business.Engagement;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Tests.Engagement;

public class DashboardServiceTests
{
    [Fact]
    public async Task Build_IncludesEveryStatus_WithZeroForMissing()
    {
        var metrics = new FakeOperationsMetrics();
        metrics.Counts[ReportStatus.Submitted] = 4;
        metrics.Counts[ReportStatus.Resolved] = 2;

        var dashboard = await new DashboardService(metrics, new FakeReportCatalog()).BuildDashboardAsync();

        Assert.Equal(Enum.GetValues<ReportStatus>().Length, dashboard.CountsByStatus.Count);
        Assert.Equal(4, dashboard.CountsByStatus[ReportStatus.Submitted]);
        Assert.Equal(0, dashboard.CountsByStatus[ReportStatus.InProgress]);
    }

    [Fact]
    public async Task Build_SortsCategoriesByCountDescending()
    {
        var catalog = new FakeReportCatalog();
        catalog.Categories.Add(new CategoryCount(1, "Ndriçimi", 3));
        catalog.Categories.Add(new CategoryCount(2, "Rrugët", 9));

        var dashboard = await new DashboardService(new FakeOperationsMetrics(), catalog).BuildDashboardAsync();

        Assert.Equal("Rrugët", dashboard.CountsByCategory[0].CategoryName);
    }

    [Fact]
    public async Task Build_NoResolvedReports_AverageIsNull()
    {
        var dashboard = await new DashboardService(new FakeOperationsMetrics(), new FakeReportCatalog())
            .BuildDashboardAsync();

        Assert.Null(dashboard.AverageResolutionTime);
    }
}
