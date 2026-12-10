using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using PerQytetin.Api.Business.Reporting;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.Exceptions;

namespace PerQytetin.Tests.Reporting;

public class ReportPhotoServiceTests : IDisposable
{
    private readonly string _uploadRoot = Path.Combine(
        Directory.GetCurrentDirectory(),
        "TestUploads",
        Guid.NewGuid().ToString("N")
    );

    [Fact]
    public async Task GetByIdAsync_PublicReport_ReturnsPhoto()
    {
        await using var db = CreateDb();
        var photo = await SeedPhoto(db);

        var result = await CreateService(db).GetByIdAsync(photo.Id, null);

        Assert.Equal(photo.Id, result.Id);
        Assert.Equal(photo.ReportId, result.ReportId);
        Assert.Equal("image/png", result.ContentType);
    }

    [Fact]
    public async Task GetByIdAsync_RejectedReportFromAnotherUser_ThrowsNotFound()
    {
        await using var db = CreateDb();
        var photo = await SeedPhoto(db, ReportStatus.Rejected);

        await Assert.ThrowsAsync<ReportNotFoundException>(() =>
            CreateService(db).GetByIdAsync(photo.Id, 20)
        );
    }

    [Fact]
    public async Task GetByReportIdAsync_OwnerOfRejectedReport_ReturnsPhoto()
    {
        await using var db = CreateDb();
        var photo = await SeedPhoto(db, ReportStatus.Rejected);

        var result = await CreateService(db).GetByReportIdAsync(photo.ReportId, 10);

        Assert.Equal(photo.Id, result.Id);
    }

    [Fact]
    public async Task DeleteAsync_Owner_RemovesPhotoAndFile()
    {
        await using var db = CreateDb();
        var photo = await SeedPhoto(db);
        var path = PhotoPath(photo.FileUrl);

        await CreateService(db).DeleteAsync(photo.Id, 10, [AppRoles.Citizen]);

        Assert.Empty(db.ReportPhotos);
        Assert.False(File.Exists(path));
    }

    [Fact]
    public async Task DeleteAsync_OtherUser_ThrowsAndKeepsPhotoAndFile()
    {
        await using var db = CreateDb();
        var photo = await SeedPhoto(db);
        var path = PhotoPath(photo.FileUrl);

        await Assert.ThrowsAsync<ReportNotFoundException>(() =>
            CreateService(db).DeleteAsync(photo.Id, 20, [AppRoles.Citizen])
        );

        Assert.Single(db.ReportPhotos);
        Assert.True(File.Exists(path));
    }

    private ReportPhotoService CreateService(AppDbContext db) =>
        new(db, new PhotoStorage(new TestWebHostEnvironment
        {
            ContentRootPath = _uploadRoot,
            WebRootPath = _uploadRoot,
        }));

    private async Task<ReportPhoto> SeedPhoto(AppDbContext db, ReportStatus status = ReportStatus.Submitted)
    {
        var category = new Category { Name = "Roads" };
        var report = new Report
        {
            ReferenceCode = $"PQ-{Guid.NewGuid():N}",
            Title = "Report",
            Description = "Description",
            Category = category,
            CategoryId = category.Id,
            CitizenId = 10,
            Status = status,
        };
        var storage = new PhotoStorage(new TestWebHostEnvironment
        {
            ContentRootPath = _uploadRoot,
            WebRootPath = _uploadRoot,
        });
        var content = new MemoryStream([1, 2, 3, 4]);
        var upload = new FormFile(content, 0, content.Length, "photo", "test.png")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/png",
        };
        var fileUrl = await storage.SaveAsync(upload);
        var photo = new ReportPhoto
        {
            FileUrl = fileUrl,
            ContentType = upload.ContentType,
            Report = report,
            ReportId = report.Id,
        };
        db.ReportPhotos.Add(photo);
        await db.SaveChangesAsync();
        return photo;
    }

    private string PhotoPath(string fileUrl) =>
        Path.Combine(_uploadRoot, "uploads", "reports", Path.GetFileName(fileUrl));

    private static AppDbContext CreateDb() =>
        new(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options
        );

    public void Dispose()
    {
        if (Directory.Exists(_uploadRoot))
        {
            Directory.Delete(_uploadRoot, recursive: true);
        }
    }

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
