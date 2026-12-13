using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using PerQytetin.Api.Business.Reporting;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Tests.Reporting;

public class ReportFacadeTests
{
    [Fact]
    public async Task GetPublicReportsAsync_DelegatesToReportService()
    {
        await using var db = CreateDb();
        var category = new Category { Name = "Roads" };
        db.Categories.Add(category);
        db.Reports.Add(new Report
        {
            ReferenceCode = "PQ-1",
            Title = "Damaged road",
            Description = "Description",
            Category = category,
            CategoryId = category.Id,
        });
        await db.SaveChangesAsync();

        var result = await CreateFacade(db).GetPublicReportsAsync(null, null, 1);

        var item = Assert.Single(result.Items);
        Assert.Equal("Damaged road", item.Title);
        Assert.Equal("Roads", item.CategoryName);
    }

    [Fact]
    public async Task IsPublicAsync_DelegatesToReportCatalog()
    {
        await using var db = CreateDb();
        db.Reports.Add(new Report { Id = 1, Status = ReportStatus.Rejected });
        await db.SaveChangesAsync();

        var result = await CreateFacade(db).IsPublicAsync(1);

        Assert.False(result);
    }

    [Fact]
    public async Task GetCountsByCategoryAsync_DelegatesToReportCatalog()
    {
        await using var db = CreateDb();
        db.Categories.AddRange(
            new Category { Name = "Active", IsActive = true },
            new Category { Name = "Inactive", IsActive = false }
        );
        await db.SaveChangesAsync();

        var result = await CreateFacade(db).GetCountsByCategoryAsync();

        var category = Assert.Single(result);
        Assert.Equal("Active", category.CategoryName);
        Assert.Equal(0, category.Count);
    }

    [Fact]
    public async Task GetActiveCategoriesAsync_DelegatesToReportService()
    {
        await using var db = CreateDb();
        db.Categories.AddRange(
            new Category { Name = "Roads", IsActive = true },
            new Category { Name = "Lighting", IsActive = true },
            new Category { Name = "Inactive", IsActive = false }
        );
        await db.SaveChangesAsync();

        var result = await CreateFacade(db).GetActiveCategoriesAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Lighting", result[0].Name);
        Assert.Equal("Roads", result[1].Name);
    }

    private static ReportFacade CreateFacade(AppDbContext db) =>
        new(
            new ReportService(
                db,
                new PhotoStorage(new TestWebHostEnvironment()),
                new DomainEventDispatcher(new ServiceCollection().BuildServiceProvider())
            ),
            new ReportCatalog(db)
        );

    private static AppDbContext CreateDb() =>
        new(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options
        );

    private sealed class TestWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "PerQytetin.Tests";
        public string ContentRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Development";
        public string WebRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}
