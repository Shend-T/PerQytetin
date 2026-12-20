using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.Business.Operations.Policies;
using PerQytetin.Api.Business.Operations.Services;
using PerQytetin.Api.Business.Reporting;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;

namespace PerQytetin.Tests.Operations;

internal sealed class RecordingDispatcher : IDomainEventDispatcher
{
    public List<IDomainEvent> Published { get; } = new();

    public Task DispatchAsync<TEvent>(TEvent domainEvent, CancellationToken ct = default)
        where TEvent : IDomainEvent
    {
        Published.Add(domainEvent);
        return Task.CompletedTask;
    }
}

internal sealed class OperationsFixture
{
    private const int CitizenRoleId = 1;
    private const int StaffRoleId = 2;
    private const int AdminRoleId = 3;

    public AppDbContext Db { get; }
    public RecordingDispatcher Recorder { get; } = new();
    public StatusChangeService StatusChanges { get; }
    public AssignmentService Assignments { get; }
    public OperationsFacade Facade { get; }
    public UserManager<ApplicationUser> UserManager { get; }

    public Department Inspection { get; }
    public Department Parks { get; }

    public ApplicationUser Citizen { get; }
    public ApplicationUser Admin { get; }
    public ApplicationUser InspectionStaff1 { get; }
    public ApplicationUser InspectionStaff2 { get; }
    public ApplicationUser ParksStaff { get; }

    public Report Report { get; }

    public OperationsFixture(
        ReportStatus reportStatus = ReportStatus.InReview,
        Func<AppDbContext, IDomainEventDispatcher>? dispatcherFactory = null
    )
    {
        Db = new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options
        );

        Db.Roles.AddRange(
            new IdentityRole<int>
            {
                Id = CitizenRoleId,
                Name = AppRoles.Citizen,
                NormalizedName = "CITIZEN",
            },
            new IdentityRole<int>
            {
                Id = StaffRoleId,
                Name = AppRoles.Staff,
                NormalizedName = "STAFF",
            },
            new IdentityRole<int>
            {
                Id = AdminRoleId,
                Name = AppRoles.Admin,
                NormalizedName = "ADMIN",
            }
        );

        Inspection = new Department
        {
            Id = 1,
            Name = "Drejtoria e Inspeksionit",
            Municipality = "Prishtina",
            ContactEmail = "inspeksioni@test.local",
        };
        Parks = new Department
        {
            Id = 2,
            Name = "Drejtoria e Parqeve",
            Municipality = "Prishtina",
            ContactEmail = "parqet@test.local",
        };
        Db.Departments.AddRange(Inspection, Parks);

        Citizen = AddUser(1, "Qytetari Test", CitizenRoleId, null);
        Admin = AddUser(2, "Admin Test", AdminRoleId, null);
        InspectionStaff1 = AddUser(3, "Staf Inspeksioni 1", StaffRoleId, Inspection);
        InspectionStaff2 = AddUser(4, "Staf Inspeksioni 2", StaffRoleId, Inspection);
        ParksStaff = AddUser(5, "Staf Parqesh", StaffRoleId, Parks);

        Db.Categories.Add(
            new Category
            {
                Id = 1,
                Name = "Ndricimi",
                Description = "Ndricimi publik",
            }
        );

        Report = new Report
        {
            Id = 1,
            ReferenceCode = "PQ-0001",
            Title = "Llamba e dëmtuar",
            Description = "Llamba nuk punon.",
            CitizenId = Citizen.Id,
            CategoryId = 1,
            Status = reportStatus,
        };
        Db.Reports.Add(Report);

        Db.SaveChanges();

        var dispatcher = dispatcherFactory?.Invoke(Db) ?? Recorder;

        var reports = new ReportCatalog(Db);

        StatusChanges = new StatusChangeService(
            Db,
            new StatusTransitionPolicy(),
            dispatcher,
            reports
        );

        var userStore = new UserStore<ApplicationUser, IdentityRole<int>, AppDbContext, int>(Db);

        UserManager = new UserManager<ApplicationUser>(
            userStore,
            null!,
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<ApplicationUser>>.Instance
        );

        Assignments = new AssignmentService(Db, UserManager, StatusChanges, reports);

        var statusService = new StatusService(Db, StatusChanges, reports);

        Facade = new OperationsFacade(
            new DepartmentService(Db),
            Assignments,
            new WorkNoteService(Db),
            statusService,
            new QueueService(reports)
        );
    }

    private ApplicationUser AddUser(int id, string fullName, int roleId, Department? department)
    {
        var user = new ApplicationUser
        {
            Id = id,
            FullName = fullName,
            UserName = $"user{id}@test.local",
            Email = $"user{id}@test.local",
            DepartmentId = department?.Id,
        };
        Db.Users.Add(user);
        Db.UserRoles.Add(new IdentityUserRole<int> { UserId = id, RoleId = roleId });
        return user;
    }

    public AssignmentRequest Request(
        int? departmentId = null,
        int? userId = null,
        DateTime? dueAt = null
    ) => new(Report.Id, departmentId ?? Inspection.Id, userId ?? InspectionStaff1.Id, dueAt);

    public async Task AssignFirstAsync()
    {
        await Assignments.AssignAsync(Request(), InspectionStaff1.Id, CancellationToken.None);
        Recorder.Published.Clear();
    }

    public async Task<ReportStatus> CurrentStatusAsync() =>
        (await Db.Reports.AsNoTracking().SingleAsync(r => r.Id == Report.Id)).Status;

    public Task<int> ActiveAssignmentCountAsync() =>
        Db.Assignments.AsNoTracking().CountAsync(a => a.ReportId == Report.Id && a.IsActive);

    public async Task AssertNothingChangedAsync(ReportStatus expectedStatus)
    {
        Assert.Equal(expectedStatus, await CurrentStatusAsync());
        Assert.Equal(0, await Db.Assignments.AsNoTracking().CountAsync());
        Assert.Equal(0, await Db.StatusChanges.AsNoTracking().CountAsync());
        Assert.Empty(Recorder.Published);
    }
}
