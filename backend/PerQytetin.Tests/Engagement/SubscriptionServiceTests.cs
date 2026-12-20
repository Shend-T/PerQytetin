using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Engagement;
using PerQytetin.Api.Business.Engagement.Handlers;
using PerQytetin.Api.Data.Engagement;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Tests.Engagement;

public class SubscriptionServiceTests
{
    [Fact]
    public async Task Subscribe_PublicReport_Twice_CreatesOneSubscription()
    {
        await using var db = TestDb.Create();
        var catalog = new FakeReportCatalog();
        catalog.PublicReportIds.Add(1);
        var service = new SubscriptionService(db, catalog);

        Assert.True(await service.SubscribeAsync(userId: 10, reportId: 1));
        Assert.True(await service.SubscribeAsync(userId: 10, reportId: 1));

        Assert.Equal(1, await db.Subscriptions.CountAsync());
    }

    [Fact]
    public async Task IsSubscribed_TrueOnlyForTheSubscribedUser()
    {
        await using var db = TestDb.Create();
        var catalog = new FakeReportCatalog();
        catalog.PublicReportIds.Add(1);
        var service = new SubscriptionService(db, catalog);

        await service.SubscribeAsync(userId: 10, reportId: 1);

        Assert.True(await service.IsSubscribedAsync(10, 1));
        Assert.False(await service.IsSubscribedAsync(11, 1));
        Assert.False(await service.IsSubscribedAsync(10, 2));
    }

    [Fact]
    public async Task Subscribe_NotPublicReport_ReturnsFalse_AndCreatesNothing()
    {
        await using var db = TestDb.Create();
        var service = new SubscriptionService(db, new FakeReportCatalog());

        Assert.False(await service.SubscribeAsync(userId: 10, reportId: 1));
        Assert.Empty(await db.Subscriptions.ToListAsync());
    }

    [Fact]
    public async Task Unsubscribe_RemovesSubscription_KeepsNotifications_AndIsIdempotent()
    {
        await using var db = TestDb.Create();
        db.Subscriptions.Add(new Subscription { UserId = 10, ReportId = 1 });
        db.Notifications.Add(new Notification { UserId = 10, ReportId = 1, Message = "x" });
        await db.SaveChangesAsync();
        var service = new SubscriptionService(db, new FakeReportCatalog());

        await service.UnsubscribeAsync(10, 1);
        await service.UnsubscribeAsync(10, 1);

        Assert.Empty(await db.Subscriptions.ToListAsync());
        Assert.Single(await db.Notifications.ToListAsync());
    }

    [Fact]
    public async Task GetForUser_ReturnsOnlyOwn_WithReportStatus()
    {
        await using var db = TestDb.Create();
        db.Reports.Add(new Report { Id = 1, ReferenceCode = "PQ-0001", Title = "Gropë", Status = ReportStatus.InReview });
        db.Reports.Add(new Report { Id = 2, Status = ReportStatus.Resolved });
        db.Subscriptions.AddRange(
            new Subscription { UserId = 10, ReportId = 1 },
            new Subscription { UserId = 11, ReportId = 2 }
        );
        await db.SaveChangesAsync();

        var result = await new SubscriptionService(db, new FakeReportCatalog()).GetForUserAsync(10, page: 1);

        var item = Assert.Single(result.Items);
        Assert.Equal(1, item.ReportId);
        Assert.Equal(ReportStatus.InReview, item.ReportStatus);
        Assert.Equal("PQ-0001", item.ReportReferenceCode);
        Assert.Equal("Gropë", item.ReportTitle);
    }

    [Fact]
    public async Task ReportSubmittedHandler_HandledTwice_CreatesOneSubscription_AndOneNotification()
    {
        await using var db = TestDb.Create();
        var handler = new ReportSubmittedHandler(
            new SubscriptionService(db, new FakeReportCatalog()),
            new NotificationService(db)
        );
        var e = TestEvents.Submitted(reportId: 1, citizenId: 10);

        await handler.HandleAsync(e);
        await handler.HandleAsync(e);
        await db.SaveChangesAsync();
        await handler.HandleAsync(e);
        await db.SaveChangesAsync();

        var subscription = Assert.Single(await db.Subscriptions.ToListAsync());
        Assert.Equal(10, subscription.UserId);
        var notification = Assert.Single(await db.Notifications.ToListAsync());
        Assert.Equal(NotificationType.ReportReceived, notification.Type);
        Assert.Contains("PQ-0001", notification.Message);
    }
}
