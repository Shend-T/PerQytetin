using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using PerQytetin.Api.Business.Engagement;
using PerQytetin.Api.Business.Engagement.Handlers;
using PerQytetin.Api.Business.Reporting;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Engagement;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Reporting;
using PerQytetin.Api.Exceptions;

namespace PerQytetin.Tests.Reporting;

public class ReportServiceTests : IDisposable
{
    private readonly string _uploadRoot = Path.Combine(
        Directory.GetCurrentDirectory(),
        "TestUploads",
        Guid.NewGuid().ToString("N")
    );

    [Fact]
    public async Task SubmitReportAsync_ValidReport_SavesReportPhotoAndEvent()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db);
        var dispatcher = new RecordingDispatcher();
        var service = CreateService(db, dispatcher);

        var result = await service.SubmitReportAsync(ValidRequest(category.Id), 10, CreatePhoto());

        var report = Assert.Single(db.Reports);
        Assert.Equal(result.ReportId, report.Id);
        Assert.Equal(result.ReferenceCode, report.ReferenceCode);
        Assert.Equal(ReportStatus.Submitted, report.Status);
        Assert.Equal(10, report.CitizenId);
        Assert.NotNull(report.Photo);
        Assert.Equal("image/png", report.Photo.ContentType);
        Assert.True(File.Exists(Path.Combine(_uploadRoot, "uploads", "reports", Path.GetFileName(report.Photo.FileUrl))));

        var domainEvent = Assert.IsType<ReportSubmitted>(Assert.Single(dispatcher.Events));
        Assert.Equal(report.Id, domainEvent.ReportId);
        Assert.Equal(report.ReferenceCode, domainEvent.ReferenceCode);
    }

    [Fact]
    public async Task SubmitReportAsync_WithObserver_SavesSubscriptionAndNotification()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db);
        var service = CreateService(db, CreateObserverDispatcher(db));

        await service.SubmitReportAsync(ValidRequest(category.Id), 10, CreatePhoto());

        var subscription = Assert.Single(await db.Subscriptions.ToListAsync());
        Assert.Equal(10, subscription.UserId);
        var notification = Assert.Single(await db.Notifications.ToListAsync());
        Assert.Equal(NotificationType.ReportReceived, notification.Type);
    }

    [Fact]
    public async Task SubmitReportAsync_MissingTitle_ThrowsAndSavesNothing()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db);
        var dispatcher = new RecordingDispatcher();
        var service = CreateService(db, dispatcher);
        var request = ValidRequest(category.Id) with { Title = " " };

        await Assert.ThrowsAsync<ReportValidationException>(() =>
            service.SubmitReportAsync(request, 10, CreatePhoto())
        );

        Assert.Empty(db.Reports);
        Assert.Empty(dispatcher.Events);
    }

    [Fact]
    public async Task SubmitReportAsync_InvalidCoordinates_ThrowsAndSavesNothing()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db);
        var dispatcher = new RecordingDispatcher();
        var service = CreateService(db, dispatcher);
        var request = ValidRequest(category.Id) with { Latitude = 91 };

        await Assert.ThrowsAsync<ReportValidationException>(() =>
            service.SubmitReportAsync(request, 10, CreatePhoto())
        );

        Assert.Empty(db.Reports);
        Assert.Empty(dispatcher.Events);
    }

    [Fact]
    public async Task SubmitReportAsync_InvalidPhoto_ThrowsAndSavesNothing()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db);
        var dispatcher = new RecordingDispatcher();
        var service = CreateService(db, dispatcher);

        await Assert.ThrowsAsync<ReportValidationException>(() =>
            service.SubmitReportAsync(
                ValidRequest(category.Id),
                10,
                CreatePhoto(fileName: "notes.txt", contentType: "text/plain")
            )
        );

        Assert.Empty(db.Reports);
        Assert.Empty(dispatcher.Events);
    }

    [Fact]
    public async Task SubmitReportAsync_InactiveCategory_ThrowsAndSavesNothing()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db, isActive: false);
        var dispatcher = new RecordingDispatcher();
        var service = CreateService(db, dispatcher);

        await Assert.ThrowsAsync<ReportValidationException>(() =>
            service.SubmitReportAsync(ValidRequest(category.Id), 10, CreatePhoto())
        );

        Assert.Empty(db.Reports);
        Assert.Empty(dispatcher.Events);
    }

    [Fact]
    public async Task GetPublicReportsAsync_ExcludesRejectedAndFiltersByCategory()
    {
        await using var db = CreateDb();
        var roads = await SeedCategory(db, "Roads");
        var lighting = await SeedCategory(db, "Lighting");
        db.Reports.AddRange(
            NewReport(roads, "Road 1"),
            NewReport(lighting, "Light 1"),
            NewReport(roads, "Rejected road", ReportStatus.Rejected)
        );
        await db.SaveChangesAsync();
        var service = CreateService(db, new RecordingDispatcher());

        var result = await service.GetPublicReportsAsync(roads.Id, null, 1);

        var item = Assert.Single(result.Items);
        Assert.Equal("Road 1", item.Title);
        Assert.Equal("Roads", item.CategoryName);
    }

    [Fact]
    public async Task GetPublicReportsAsync_SecondPage_ReturnsRemainingItems()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db);
        db.Reports.AddRange(Enumerable.Range(1, 25).Select(i => NewReport(category, $"Report {i}")));
        await db.SaveChangesAsync();
        var service = CreateService(db, new RecordingDispatcher());

        var result = await service.GetPublicReportsAsync(null, null, 2);

        Assert.Equal(25, result.TotalCount);
        Assert.Equal(5, result.Items.Count);
        Assert.Equal(2, result.Page);
    }

    [Fact]
    public async Task GetReportDetailsAsync_RejectedReportFromAnotherUser_ReturnsNotFound()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db);
        var report = NewReport(category, "Rejected report", ReportStatus.Rejected);
        report.CitizenId = 10;
        db.Reports.Add(report);
        await db.SaveChangesAsync();
        var service = CreateService(db, new RecordingDispatcher());

        await Assert.ThrowsAsync<ReportNotFoundException>(() =>
            service.GetReportDetailsAsync(report.ReferenceCode, 20)
        );
    }

    [Fact]
    public async Task GetReportDetailsAsync_RejectedReportFromOwner_ReturnsDetails()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db);
        var report = NewReport(category, "Rejected report", ReportStatus.Rejected);
        report.CitizenId = 10;
        db.Reports.Add(report);
        await db.SaveChangesAsync();
        var service = CreateService(db, new RecordingDispatcher());

        var result = await service.GetReportDetailsAsync(report.ReferenceCode, 10);

        Assert.Equal(report.ReferenceCode, result.ReferenceCode);
        Assert.Equal(ReportStatus.Rejected, result.Status);
    }

    [Fact]
    public async Task GetMyReportsAsync_ReturnsOnlyOwnIncludingRejected()
    {
        await using var db = CreateDb();
        var category = await SeedCategory(db);
        var ownPublic = NewReport(category, "Own public");
        ownPublic.CitizenId = 10;
        var ownRejected = NewReport(category, "Own rejected", ReportStatus.Rejected);
        ownRejected.CitizenId = 10;
        var other = NewReport(category, "Other user");
        other.CitizenId = 20;
        db.Reports.AddRange(ownPublic, ownRejected, other);
        await db.SaveChangesAsync();
        var service = CreateService(db, new RecordingDispatcher());

        var result = await service.GetMyReportsAsync(10, 1);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Contains(result.Items, item => item.Status == ReportStatus.Rejected);
    }

    [Fact]
    public async Task GetActiveCategoriesAsync_ReturnsOnlyActiveOrderedByName()
    {
        await using var db = CreateDb();
        db.Categories.AddRange(
            new Category { Name = "Roads", IsActive = true },
            new Category { Name = "Lighting", IsActive = true },
            new Category { Name = "Old", IsActive = false }
        );
        await db.SaveChangesAsync();
        var service = CreateService(db, new RecordingDispatcher());

        var result = await service.GetActiveCategoriesAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Lighting", result[0].Name);
        Assert.Equal("Roads", result[1].Name);
    }

    private ReportService CreateService(AppDbContext db, IDomainEventDispatcher dispatcher) =>
        new(
            db,
            new PhotoStorage(new TestWebHostEnvironment
            {
                ContentRootPath = _uploadRoot,
                WebRootPath = _uploadRoot,
            }),
            dispatcher
        );

    private static AppDbContext CreateDb() =>
        new(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options
        );

    private static SubmitReportRequest ValidRequest(int categoryId) =>
        new("Damaged road", "There is a large pothole in the road.", categoryId, 42.65m, 21.16m);

    private static FormFile CreatePhoto(string fileName = "test.png", string contentType = "image/png")
    {
        var content = new MemoryStream([1, 2, 3, 4]);
        return new FormFile(content, 0, content.Length, "photo", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType,
        };
    }

    private static async Task<Category> SeedCategory(AppDbContext db, string name = "Roads", bool isActive = true)
    {
        var category = new Category { Name = name, IsActive = isActive };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    private static Report NewReport(Category category, string title, ReportStatus status = ReportStatus.Submitted) =>
        new()
        {
            ReferenceCode = $"PQ-{Guid.NewGuid():N}",
            Title = title,
            Description = "Description",
            Category = category,
            CategoryId = category.Id,
            Status = status,
            CreatedAt = DateTime.UtcNow,
        };

    private static IDomainEventDispatcher CreateObserverDispatcher(AppDbContext db)
    {
        var handler = new ReportSubmittedHandler(
            new SubscriptionService(db, new ReportCatalog(db)),
            new NotificationService(db)
        );
        var services = new ServiceCollection()
            .AddSingleton<IDomainEventHandler<ReportSubmitted>>(handler)
            .BuildServiceProvider();
        return new DomainEventDispatcher(services);
    }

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

    private sealed class RecordingDispatcher : IDomainEventDispatcher
    {
        public List<IDomainEvent> Events { get; } = [];

        public Task DispatchAsync<TEvent>(TEvent domainEvent, CancellationToken ct = default)
            where TEvent : IDomainEvent
        {
            Events.Add(domainEvent);
            return Task.CompletedTask;
        }
    }
}
