using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PerQytetin.Api.Business.Engagement;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Engagement;
using PerQytetin.Api.Presentation.Engagement;

namespace PerQytetin.Tests.Engagement;

public class NotificationServiceTests
{
    // Skenari C2 (SAD 6.2): 3 abonentë, njëri është autori → saktësisht 2 njoftime.
    [Fact]
    public async Task NotifySubscribers_CreatesExactlyOnePerSubscriber_ExceptAuthor()
    {
        await using var db = TestDb.Create();
        db.Subscriptions.AddRange(
            new Subscription { UserId = 10, ReportId = 1 },
            new Subscription { UserId = 11, ReportId = 1 },
            new Subscription { UserId = 99, ReportId = 1 }
        );
        await db.SaveChangesAsync();

        var created = await new NotificationService(db).NotifySubscribersAsync(
            TestEvents.StatusChanged(reportId: 1, authorId: 99)
        );
        await db.SaveChangesAsync(); // publikuesi ruan

        var notifications = await db.Notifications.ToListAsync();
        Assert.Equal(2, created);
        Assert.Equal(2, notifications.Count);
        Assert.DoesNotContain(notifications, n => n.UserId == 99);
        Assert.All(notifications, n => Assert.Equal(NotificationType.StatusChanged, n.Type));
        Assert.All(notifications, n => Assert.False(n.IsRead));
    }

    [Fact]
    public async Task NotifySubscribers_WithoutSubscribers_CreatesNothing()
    {
        await using var db = TestDb.Create();

        var created = await new NotificationService(db).NotifySubscribersAsync(
            TestEvents.StatusChanged(reportId: 1, authorId: 99)
        );
        await db.SaveChangesAsync();

        Assert.Equal(0, created);
        Assert.Empty(await db.Notifications.ToListAsync());
    }

    [Fact]
    public async Task NotifySubscribers_DoesNotSave_PublisherSaves()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var db = TestDb.Create(dbName);
        db.Subscriptions.Add(new Subscription { UserId = 10, ReportId = 1 });
        await db.SaveChangesAsync();

        await new NotificationService(db).NotifySubscribersAsync(TestEvents.StatusChanged(1, authorId: 99));

        // Para SaveChanges të publikuesit: asgjë në bazë (i njëjti transaksion me statusin).
        await using (var before = TestDb.Create(dbName))
        {
            Assert.Equal(0, await before.Notifications.CountAsync());
        }

        await db.SaveChangesAsync();

        await using var after = TestDb.Create(dbName);
        Assert.Equal(1, await after.Notifications.CountAsync());
    }

    [Fact]
    public async Task StatusMessage_ContainsReferenceCode_AlbanianStatus_AndPublicNoteOnly()
    {
        await using var db = TestDb.Create();
        db.Subscriptions.Add(new Subscription { UserId = 10, ReportId = 7 });
        await db.SaveChangesAsync();

        await new NotificationService(db).NotifySubscribersAsync(
            TestEvents.StatusChanged(7, authorId: 99, publicNote: "Ekipi del nesër.")
        );
        await db.SaveChangesAsync();

        var message = (await db.Notifications.SingleAsync()).Message;
        Assert.Contains("PQ-0007", message);
        Assert.Contains("Në punë", message);
        Assert.Contains("Ekipi del nesër.", message);
    }

    // ENG-10: njoftimi i tjetërkujt → false dhe nuk ndryshon.
    [Fact]
    public async Task MarkRead_OtherUsersNotification_ReturnsFalse_AndChangesNothing()
    {
        await using var db = TestDb.Create();
        var notification = new Notification { UserId = 10, ReportId = 1, Message = "x" };
        db.Notifications.Add(notification);
        await db.SaveChangesAsync();

        var result = await new NotificationService(db).MarkReadAsync(notification.Id, userId: 11);

        Assert.False(result);
        Assert.False((await db.Notifications.SingleAsync()).IsRead);
    }

    [Fact]
    public async Task MarkRead_OwnNotification_IsIdempotent()
    {
        await using var db = TestDb.Create();
        var notification = new Notification { UserId = 10, ReportId = 1, Message = "x" };
        db.Notifications.Add(notification);
        await db.SaveChangesAsync();
        var service = new NotificationService(db);

        Assert.True(await service.MarkReadAsync(notification.Id, userId: 10));
        Assert.True(await service.MarkReadAsync(notification.Id, userId: 10));
        Assert.Equal(0, await service.GetUnreadCountAsync(10));
    }

    // ENG-09: vetëm njoftimet e përdoruesit.
    [Fact]
    public async Task MarkAllRead_OnlyAffectsOwnNotifications()
    {
        await using var db = TestDb.Create();
        db.Notifications.AddRange(
            new Notification { UserId = 10, ReportId = 1, Message = "a" },
            new Notification { UserId = 10, ReportId = 2, Message = "b" },
            new Notification { UserId = 11, ReportId = 1, Message = "c" }
        );
        await db.SaveChangesAsync();
        var service = new NotificationService(db);

        var marked = await service.MarkAllReadAsync(10);

        Assert.Equal(2, marked);
        Assert.Equal(0, await service.GetUnreadCountAsync(10));
        Assert.Equal(1, await service.GetUnreadCountAsync(11));
    }

    [Fact]
    public async Task GetForUser_ReturnsOnlyOwn_NewestFirst_Paged()
    {
        await using var db = TestDb.Create();
        var start = DateTime.UtcNow.AddHours(-1);
        for (var i = 0; i < 25; i++)
        {
            db.Notifications.Add(
                new Notification { UserId = 10, ReportId = 1, Message = $"n{i}", CreatedAt = start.AddMinutes(i) }
            );
        }
        db.Notifications.Add(new Notification { UserId = 11, ReportId = 1, Message = "tjetër" });
        await db.SaveChangesAsync();
        var service = new NotificationService(db);

        var page1 = await service.GetForUserAsync(10, page: 1);
        var page2 = await service.GetForUserAsync(10, page: 2);

        Assert.Equal(25, page1.TotalCount);
        Assert.Equal(20, page1.Items.Count);
        Assert.Equal(5, page2.Items.Count);
        Assert.Equal("n24", page1.Items[0].Message);
        Assert.DoesNotContain(page1.Items.Concat(page2.Items), n => n.Message == "tjetër");
    }

    // Observer nga fillimi në fund: dispatcher → ReportStatusChangedHandler → NotificationService.
    [Fact]
    public async Task Dispatcher_ReportStatusChanged_ReachesHandler_AndCreatesNotifications()
    {
        var dbName = Guid.NewGuid().ToString();
        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(dbName));
        services.AddEngagementModule();
        await using var provider = services.BuildServiceProvider();

        await using (var scope = provider.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Subscriptions.AddRange(
                new Subscription { UserId = 10, ReportId = 1 },
                new Subscription { UserId = 11, ReportId = 1 }
            );
            await db.SaveChangesAsync();
        }

        await using (var scope = provider.CreateAsyncScope())
        {
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDomainEventDispatcher>();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await dispatcher.DispatchAsync(TestEvents.StatusChanged(1, authorId: 99));
            await db.SaveChangesAsync();

            Assert.Equal(2, await db.Notifications.CountAsync());
        }
    }
}
