using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Reporting;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.DTOs.Reporting;
using PerQytetin.Api.Exceptions;

namespace PerQytetin.Tests.Reporting;

public class CategoryServiceTests
{
    [Fact]
    public async Task GetActiveAsync_ReturnsOnlyActiveOrderedByName()
    {
        await using var db = CreateDb();
        db.Categories.AddRange(
            new Category { Name = "Roads", IsActive = true },
            new Category { Name = "Lighting", IsActive = true },
            new Category { Name = "Old", IsActive = false }
        );
        await db.SaveChangesAsync();

        var result = await new CategoryService(db).GetActiveAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Lighting", result[0].Name);
        Assert.Equal("Roads", result[1].Name);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingCategory_ReturnsCategory()
    {
        await using var db = CreateDb();
        var category = new Category { Name = "Roads", Description = "Road issues" };
        db.Categories.Add(category);
        await db.SaveChangesAsync();

        var result = await new CategoryService(db).GetByIdAsync(category.Id);

        Assert.NotNull(result);
        Assert.Equal(category.Name, result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_MissingCategory_ReturnsNull()
    {
        await using var db = CreateDb();

        var result = await new CategoryService(db).GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesActiveCategory()
    {
        await using var db = CreateDb();
        var request = new CreateCategoryRequest("Lighting", "Street lighting issues");

        var result = await new CategoryService(db).CreateAsync(request);

        var category = Assert.Single(db.Categories);
        Assert.True(category.IsActive);
        Assert.Equal(request.Name, category.Name);
        Assert.Equal(result.Id, category.Id);
    }

    [Fact]
    public async Task CreateAsync_DuplicateName_ThrowsAndDoesNotCreateAnother()
    {
        await using var db = CreateDb();
        db.Categories.Add(new Category { Name = "Roads" });
        await db.SaveChangesAsync();
        var request = new CreateCategoryRequest("Roads", "Another description");

        await Assert.ThrowsAsync<ReportValidationException>(() =>
            new CategoryService(db).CreateAsync(request)
        );

        Assert.Equal(1, await db.Categories.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_MissingName_Throws()
    {
        await using var db = CreateDb();
        var request = new CreateCategoryRequest(" ", "Description");

        await Assert.ThrowsAsync<ReportValidationException>(() =>
            new CategoryService(db).CreateAsync(request)
        );

        Assert.Empty(db.Categories);
    }

    private static AppDbContext CreateDb() =>
        new(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options
        );
}
