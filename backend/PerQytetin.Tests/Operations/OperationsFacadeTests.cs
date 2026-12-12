using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Engagement;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Presentation.Engagement;

namespace PerQytetin.Tests.Operations;

public class OperationsFacadeTests
{
    // E gjeneruar me AI, por e bere 'double check'
    [Fact]
    public async Task ChangeStatus_LegalTransition_PersistsStatus_History_AndPublishesEvent()
    {
        var f = new OperationsFixture(ReportStatus.Submitted);

        var result = await f.Facade.ChangeStatusAsync(
            f.Report.Id,
            new StatusChangeRequest(ReportStatus.InReview, "  Po e shqyrtojme  "),
            f.InspectionStaff1.Id,
            CancellationToken.None
        );

        Assert.Equal(ReportStatus.Submitted, result.FromStatus);
        Assert.Equal(ReportStatus.InReview, result.ToStatus);
        Assert.Equal("Po e shqyrtojme", result.Note);
        Assert.Equal(ReportStatus.InReview, await f.CurrentStatusAsync());

        var stored = await f.Db.StatusChanges.AsNoTracking().SingleAsync();
        Assert.Equal(ReportStatus.InReview, stored.ToStatus);

        var published = Assert.IsType<ReportStatusChanged>(Assert.Single(f.Recorder.Published));
        Assert.Equal(ReportStatus.Submitted, published.FromStatus);
        Assert.Equal(ReportStatus.InReview, published.ToStatus);
        Assert.Equal("Po e shqyrtojme", published.PublicNote);
    }

    [Theory]
    [InlineData(ReportStatus.Submitted, ReportStatus.Resolved)]
    [InlineData(ReportStatus.Submitted, ReportStatus.InProgress)]
    [InlineData(ReportStatus.Resolved, ReportStatus.InReview)]
    [InlineData(ReportStatus.Rejected, ReportStatus.InReview)]
    public async Task ChangeStatus_IllegalTransition_Throws_AndChangesNothing(
        ReportStatus from,
        ReportStatus to
    )
    {
        var f = new OperationsFixture(from);

        await Assert.ThrowsAsync<InvalidStatusTransitionException>(() =>
            f.Facade.ChangeStatusAsync(
                f.Report.Id,
                new StatusChangeRequest(to, null),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );

        await f.AssertNothingChangedAsync(from);
    }

    [Fact]
    public async Task ChangeStatus_ToAssigned_IsRefused_EvenFromInReview()
    {
        var f = new OperationsFixture(ReportStatus.InReview);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            f.Facade.ChangeStatusAsync(
                f.Report.Id,
                new StatusChangeRequest(ReportStatus.Assigned, null),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );

        await f.AssertNothingChangedAsync(ReportStatus.InReview);
    }

    [Fact]
    public async Task ChangeStatus_NoteTooLong_Throws_AndChangesNothing()
    {
        var f = new OperationsFixture(ReportStatus.Submitted);
        var note = new string('x', 201);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            f.Facade.ChangeStatusAsync(
                f.Report.Id,
                new StatusChangeRequest(ReportStatus.InReview, note),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );

        await f.AssertNothingChangedAsync(ReportStatus.Submitted);
    }

    [Fact]
    public async Task ChangeStatus_UnknownReport_ThrowsNotFound()
    {
        var f = new OperationsFixture();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            f.Facade.ChangeStatusAsync(
                999,
                new StatusChangeRequest(ReportStatus.InReview, null),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );
    }

    [Fact]
    public async Task ChangeStatus_FullHappyPath_ReachesResolved()
    {
        var f = new OperationsFixture(ReportStatus.Submitted);
        var staff = f.InspectionStaff1.Id;

        await f.Facade.ChangeStatusAsync(
            f.Report.Id,
            new StatusChangeRequest(ReportStatus.InReview, null),
            staff,
            CancellationToken.None
        );
        await f.Facade.AssignAsync(f.Request(), staff, CancellationToken.None);
        await f.Facade.ChangeStatusAsync(
            f.Report.Id,
            new StatusChangeRequest(ReportStatus.InProgress, null),
            staff,
            CancellationToken.None
        );
        await f.Facade.ChangeStatusAsync(
            f.Report.Id,
            new StatusChangeRequest(ReportStatus.Resolved, null),
            staff,
            CancellationToken.None
        );

        Assert.Equal(ReportStatus.Resolved, await f.CurrentStatusAsync());
        Assert.Equal(4, await f.Db.StatusChanges.AsNoTracking().CountAsync());
        Assert.Equal(4, f.Recorder.Published.Count);
    }

    [Fact]
    public async Task ChangeStatus_Reject_DeactivatesTheActiveAssignment()
    {
        var f = new OperationsFixture();
        await f.AssignFirstAsync();

        await f.Facade.ChangeStatusAsync(
            f.Report.Id,
            new StatusChangeRequest(ReportStatus.Rejected, "Dublikate"),
            f.InspectionStaff1.Id,
            CancellationToken.None
        );

        Assert.Equal(ReportStatus.Rejected, await f.CurrentStatusAsync());
        Assert.Equal(0, await f.ActiveAssignmentCountAsync());
        Assert.Single(f.Recorder.Published);
    }

    [Fact]
    public async Task Assign_NotifiesEverySubscriberExactlyOnce_ExceptTheAuthor()
    {
        var services = new ServiceCollection();
        OperationsFixture? fixture = null;
        services.AddSingleton<AppDbContext>(_ => fixture!.Db);
        services.AddEngagementModule();
        await using var provider = services.BuildServiceProvider();

        fixture = new OperationsFixture(
            ReportStatus.InReview,
            _ => provider.GetRequiredService<IDomainEventDispatcher>()
        );
        var f = fixture;

        f.Db.Subscriptions.AddRange(
            new Subscription { UserId = f.Citizen.Id, ReportId = f.Report.Id },
            new Subscription { UserId = f.InspectionStaff1.Id, ReportId = f.Report.Id },
            new Subscription { UserId = f.ParksStaff.Id, ReportId = f.Report.Id }
        );
        await f.Db.SaveChangesAsync();

        await f.Facade.AssignAsync(f.Request(), f.InspectionStaff1.Id, CancellationToken.None);

        var notifications = await f.Db.Notifications.AsNoTracking().ToListAsync();
        Assert.Equal(2, notifications.Count);
        Assert.All(notifications, n => Assert.Equal(NotificationType.StatusChanged, n.Type));
        Assert.Contains(notifications, n => n.UserId == f.Citizen.Id);
        Assert.Contains(notifications, n => n.UserId == f.ParksStaff.Id);
        Assert.DoesNotContain(notifications, n => n.UserId == f.InspectionStaff1.Id);
    }

    [Fact]
    public async Task Assign_Refused_CreatesNoNotifications()
    {
        var services = new ServiceCollection();
        OperationsFixture? fixture = null;
        services.AddSingleton<AppDbContext>(_ => fixture!.Db);
        services.AddEngagementModule();
        await using var provider = services.BuildServiceProvider();

        fixture = new OperationsFixture(
            ReportStatus.Submitted,
            _ => provider.GetRequiredService<IDomainEventDispatcher>()
        );
        var f = fixture;

        f.Db.Subscriptions.Add(new Subscription { UserId = f.Citizen.Id, ReportId = f.Report.Id });
        await f.Db.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidStatusTransitionException>(() =>
            f.Facade.AssignAsync(f.Request(), f.InspectionStaff1.Id, CancellationToken.None)
        );

        Assert.Equal(0, await f.Db.Notifications.AsNoTracking().CountAsync());
    }
}
