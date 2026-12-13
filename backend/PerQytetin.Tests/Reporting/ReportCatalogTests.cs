using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Reporting;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Tests.Reporting;

public class ReportCatalogTests
{
    [Theory]
    [InlineData(ReportStatus.Submitted)]
    [InlineData(ReportStatus.InReview)]
    [InlineData(ReportStatus.Assigned)]
    [InlineData(ReportStatus.InProgress)]
    [InlineData(ReportStatus.Resolved)]
    public async Task IsPublicAsync_NonRejectedReport_ReturnsTrue(ReportStatus status)
    {
        await using var db = CreateDb();
        db.Reports.Add(new Report { Id = 1, Status = status });
        await db.SaveChangesAsync();

        var result = await new ReportCatalog(db).IsPublicAsync(1, default);

        Assert.True(result);
    }

    [Fact]
    public async Task IsPublicAsync_RejectedReport_ReturnsFalse()
    {
        await using var db = CreateDb();
        db.Reports.Add(new Report { Id = 1, Status = ReportStatus.Rejected });
        await db.SaveChangesAsync();

        var result = await new ReportCatalog(db).IsPublicAsync(1, default);

        Assert.False(result);
    }

    [Fact]
    public async Task IsPublicAsync_MissingReport_ReturnsFalse()
    {
        await using var db = CreateDb();

        var result = await new ReportCatalog(db).IsPublicAsync(999, default);

        Assert.False(result);
    }

    [Fact]
    public async Task GetCountsByCategoryAsync_CountsReportsAndIncludesEmptyCategories()
    {
        await using var db = CreateDb();
        db.Categories.AddRange(
            new Category { Id = 1, Name = "Roads" },
            new Category { Id = 2, Name = "Lighting" }
        );
        db.Reports.AddRange(
            new Report { CategoryId = 1, Status = ReportStatus.Submitted },
            new Report { CategoryId = 1, Status = ReportStatus.Resolved },
            new Report { CategoryId = 1, Status = ReportStatus.Rejected }
        );
        await db.SaveChangesAsync();

        var result = await new ReportCatalog(db).GetCountsByCategoryAsync(default);

        Assert.Equal(2, result.Count);
        Assert.Equal("Lighting", result[0].CategoryName);
        Assert.Equal(0, result[0].Count);
        Assert.Equal("Roads", result[1].CategoryName);
        Assert.Equal(3, result[1].Count);
    }

    [Fact]
    public async Task GetCountsByCategoryAsync_ExcludesInactiveCategories()
    {
        await using var db = CreateDb();
        db.Categories.AddRange(
            new Category { Id = 1, Name = "Active", IsActive = true },
            new Category { Id = 2, Name = "Inactive", IsActive = false }
        );
        await db.SaveChangesAsync();

        var result = await new ReportCatalog(db).GetCountsByCategoryAsync(default);

        var category = Assert.Single(result);
        Assert.Equal(1, category.CategoryId);
        Assert.Equal(0, category.Count);
    }

    private static AppDbContext CreateDb() =>
        new(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options
        );
}
