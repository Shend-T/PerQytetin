using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Exceptions;

namespace PerQytetin.Tests.Operations;

public class AssignmentServiceTests
{
    [Fact]
    public async Task Assign_InReviewReport_CreatesAssignment_MovesToAssigned_AndPublishesOneEvent()
    {
        var f = new OperationsFixture();

        var result = await f.Assignments.AssignAsync(
            f.Request(),
            f.InspectionStaff1.Id,
            CancellationToken.None
        );

        Assert.True(result.IsActive);
        Assert.Equal(f.Inspection.Name, result.DepartmentName);
        Assert.Equal(f.InspectionStaff1.FullName, result.AssignedToUserName);
        Assert.Equal(ReportStatus.Assigned, await f.CurrentStatusAsync());

        var change = await f.Db.StatusChanges.AsNoTracking().SingleAsync();
        Assert.Equal(ReportStatus.InReview, change.FromStatus);
        Assert.Equal(ReportStatus.Assigned, change.ToStatus);
        Assert.Equal(f.InspectionStaff1.Id, change.ChangedByUserId);

        var published = Assert.IsType<ReportStatusChanged>(Assert.Single(f.Recorder.Published));

        Assert.Equal(f.Report.Id, published.ReportId);
        Assert.Equal(ReportStatus.InReview, published.FromStatus);
        Assert.Equal(ReportStatus.Assigned, published.ToStatus);
        Assert.Equal(f.InspectionStaff1.Id, published.ChangedByUserId);
    }

    [Theory]
    [InlineData(ReportStatus.Submitted)]
    [InlineData(ReportStatus.Assigned)]
    [InlineData(ReportStatus.InProgress)]
    [InlineData(ReportStatus.Resolved)]
    [InlineData(ReportStatus.Rejected)]
    public async Task Assign_ReportNotInReview_Throws_AndChangesNothing(ReportStatus status)
    {
        var f = new OperationsFixture(status);

        await Assert.ThrowsAsync<InvalidStatusTransitionException>(() =>
            f.Assignments.AssignAsync(f.Request(), f.InspectionStaff1.Id, CancellationToken.None)
        );

        await f.AssertNothingChangedAsync(status);
    }

    [Fact]
    public async Task Assign_ReportAlreadyHasActiveAssignment_Throws()
    {
        var f = new OperationsFixture();
        await f.AssignFirstAsync();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            f.Assignments.AssignAsync(
                f.Request(userId: f.InspectionStaff2.Id),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );

        Assert.Equal(1, await f.ActiveAssignmentCountAsync());
    }

    [Fact]
    public async Task Assign_UnknownReport_ThrowsNotFound()
    {
        var f = new OperationsFixture();

        var request = new AssignmentRequest(999, f.Inspection.Id, f.InspectionStaff1.Id, null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            f.Assignments.AssignAsync(request, f.InspectionStaff1.Id, CancellationToken.None)
        );
    }

    [Fact]
    public async Task Assign_AssigneeIsNotStaff_Throws_AndChangesNothing()
    {
        var f = new OperationsFixture();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            f.Assignments.AssignAsync(
                f.Request(userId: f.Citizen.Id),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );

        await f.AssertNothingChangedAsync(ReportStatus.InReview);
    }

    [Fact]
    public async Task Assign_AssigneeBelongsToOtherDepartment_Throws_AndChangesNothing()
    {
        var f = new OperationsFixture();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            f.Assignments.AssignAsync(
                f.Request(userId: f.ParksStaff.Id),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );

        await f.AssertNothingChangedAsync(ReportStatus.InReview);
    }

    [Fact]
    public async Task Assign_StaffActorOutsideTargetDepartment_ThrowsUnauthorized()
    {
        var f = new OperationsFixture();

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            f.Assignments.AssignAsync(f.Request(), f.ParksStaff.Id, CancellationToken.None)
        );

        await f.AssertNothingChangedAsync(ReportStatus.InReview);
    }

    [Fact]
    public async Task Assign_CitizenActor_ThrowsUnauthorized()
    {
        var f = new OperationsFixture();

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            f.Assignments.AssignAsync(f.Request(), f.Citizen.Id, CancellationToken.None)
        );

        await f.AssertNothingChangedAsync(ReportStatus.InReview);
    }

    [Fact]
    public async Task Assign_AdminActor_CanAssignToAnyDepartment()
    {
        var f = new OperationsFixture();

        var result = await f.Assignments.AssignAsync(
            f.Request(departmentId: f.Parks.Id, userId: f.ParksStaff.Id),
            f.Admin.Id,
            CancellationToken.None
        );

        Assert.Equal(f.Parks.Id, result.DepartmentId);
        Assert.Equal(ReportStatus.Assigned, await f.CurrentStatusAsync());
    }

    [Fact]
    public async Task Assign_DueDateInThePast_Throws_AndChangesNothing()
    {
        var f = new OperationsFixture();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            f.Assignments.AssignAsync(
                f.Request(dueAt: DateTime.UtcNow.AddDays(-1)),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );

        await f.AssertNothingChangedAsync(ReportStatus.InReview);
    }

    [Fact]
    public async Task Assign_DueDateWithoutTimeZone_IsStoredAsUtc()
    {
        var f = new OperationsFixture();

        var due = DateTime.SpecifyKind(DateTime.UtcNow.AddDays(7), DateTimeKind.Unspecified);

        var result = await f.Assignments.AssignAsync(
            f.Request(dueAt: due),
            f.InspectionStaff1.Id,
            CancellationToken.None
        );

        Assert.NotNull(result.DueAt);
        Assert.Equal(DateTimeKind.Utc, result.DueAt!.Value.Kind);
        Assert.Equal(due.Ticks, result.DueAt.Value.Ticks);
    }

    [Fact]
    public async Task Assign_WithoutDueDate_IsAllowed()
    {
        var f = new OperationsFixture();

        var result = await f.Assignments.AssignAsync(
            f.Request(),
            f.InspectionStaff1.Id,
            CancellationToken.None
        );

        Assert.Null(result.DueAt);
    }

    [Fact]
    public async Task Reassign_ReplacesActiveAssignment_WithoutChangingStatusOrPublishingEvents()
    {
        var f = new OperationsFixture();
        await f.AssignFirstAsync();

        var result = await f.Assignments.ReassignAsync(
            f.Report.Id,
            new AssignmentRequest(f.Report.Id, f.Inspection.Id, f.InspectionStaff2.Id, null),
            f.InspectionStaff1.Id,
            CancellationToken.None
        );

        Assert.Equal(f.InspectionStaff2.Id, result.AssignedToUserId);
        Assert.Equal(f.InspectionStaff2.FullName, result.AssignedToUserName);
        Assert.Equal(f.Inspection.Name, result.DepartmentName);

        Assert.Equal(1, await f.ActiveAssignmentCountAsync());
        Assert.Equal(2, await f.Db.Assignments.AsNoTracking().CountAsync());

        var active = await f.Db.Assignments.AsNoTracking().SingleAsync(a => a.IsActive);

        Assert.Equal(f.InspectionStaff2.Id, active.AssignedToUserId);

        Assert.Equal(ReportStatus.Assigned, await f.CurrentStatusAsync());
        Assert.Equal(1, await f.Db.StatusChanges.AsNoTracking().CountAsync());
        Assert.Empty(f.Recorder.Published);
    }

    [Fact]
    public async Task Reassign_ReportWithoutActiveAssignment_Throws()
    {
        var f = new OperationsFixture(ReportStatus.Assigned);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            f.Assignments.ReassignAsync(
                f.Report.Id,
                new AssignmentRequest(f.Report.Id, f.Inspection.Id, f.InspectionStaff2.Id, null),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );
    }

    [Theory]
    [InlineData(ReportStatus.Submitted)]
    [InlineData(ReportStatus.InReview)]
    [InlineData(ReportStatus.Resolved)]
    [InlineData(ReportStatus.Rejected)]
    public async Task Reassign_ReportNotAssignedOrInProgress_Throws(ReportStatus status)
    {
        var f = new OperationsFixture(status);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            f.Assignments.ReassignAsync(
                f.Report.Id,
                new AssignmentRequest(f.Report.Id, f.Inspection.Id, f.InspectionStaff2.Id, null),
                f.InspectionStaff1.Id,
                CancellationToken.None
            )
        );
    }

    [Fact]
    public async Task Reassign_StaffFromAnotherDepartment_ThrowsUnauthorized()
    {
        var f = new OperationsFixture();
        await f.AssignFirstAsync();

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            f.Assignments.ReassignAsync(
                f.Report.Id,
                new AssignmentRequest(f.Report.Id, f.Parks.Id, f.ParksStaff.Id, null),
                f.ParksStaff.Id,
                CancellationToken.None
            )
        );

        Assert.Equal(1, await f.ActiveAssignmentCountAsync());
    }

    [Fact]
    public async Task Reassign_Admin_CanMoveReportToAnotherDepartment()
    {
        var f = new OperationsFixture();
        await f.AssignFirstAsync();

        var result = await f.Assignments.ReassignAsync(
            f.Report.Id,
            new AssignmentRequest(f.Report.Id, f.Parks.Id, f.ParksStaff.Id, null),
            f.Admin.Id,
            CancellationToken.None
        );

        Assert.Equal(f.Parks.Id, result.DepartmentId);
        Assert.Equal(1, await f.ActiveAssignmentCountAsync());
    }

    [Fact]
    public async Task GetActiveAssignment_ReturnsNull_WhenNone_AndHistoryIsNewestFirst()
    {
        var f = new OperationsFixture();

        Assert.Null(
            await f.Assignments.GetActiveAssignmentAsync(f.Report.Id, CancellationToken.None)
        );

        await f.AssignFirstAsync();

        await f.Assignments.ReassignAsync(
            f.Report.Id,
            new AssignmentRequest(f.Report.Id, f.Inspection.Id, f.InspectionStaff2.Id, null),
            f.InspectionStaff1.Id,
            CancellationToken.None
        );

        var active = await f.Assignments.GetActiveAssignmentAsync(
            f.Report.Id,
            CancellationToken.None
        );

        Assert.Equal(f.InspectionStaff2.Id, active!.AssignedToUserId);

        var history = await f.Assignments.GetAssignmentHistoryAsync(
            f.Report.Id,
            CancellationToken.None
        );

        Assert.Equal(2, history.Count);
        Assert.True(history[0].IsActive);
        Assert.False(history[1].IsActive);
    }
}
