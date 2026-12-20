using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings.Operations;

namespace PerQytetin.Api.Business.Operations.Services;

public class AssignmentService : IAssignmentService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly StatusChangeService _statusChanges;
    private readonly IReportCatalog _reports;

    public AssignmentService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        StatusChangeService statusPolicy,
        IReportCatalog reports
    )
    {
        _context = context;
        _userManager = userManager;
        _statusChanges = statusPolicy;
        _reports = reports;
    }

    public async Task<AssignmentResponse> AssignAsync(
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken ct
    )
    {
        var report = await _reports.FindReportAsync(request.ReportId, ct);

        if (report is null)
            throw new NotFoundException("Raporti nuk u gjet.");

        var hasActiveAssignment = await _context.Assignments.AnyAsync(
            a => a.ReportId == report.Id && a.IsActive,
            ct
        );

        if (hasActiveAssignment)
            throw new BusinessRuleException("Ky raport vetem se eshte caktuar.");

        var (department, assignedUser) = await ValidateAssignmentAsync(
            request,
            assignedByUserId,
            ct
        );

        await _statusChanges.ApplyAsync(
            report,
            ReportStatus.Assigned,
            assignedByUserId,
            "Raporti u caktua.",
            ct
        );

        var assignment = new Assignment
        {
            ReportId = report.Id,
            DepartmentId = department.Id,
            AssignedToUserId = assignedUser.Id,
            AssignedAt = DateTime.UtcNow,
            DueAt = ToUtc(request.DueAt),
            IsActive = true,
            Department = department,
            AssignedToUser = assignedUser,
        };

        _context.Assignments.Add(assignment);

        await _context.SaveChangesAsync(ct);

        return AssignmentMappings.ToAssignmentResponse(assignment);
    }

    public async Task<AssignmentResponse?> GetActiveAssignmentAsync(
        int reportId,
        CancellationToken ct
    )
    {
        var assignment = await _context
            .Assignments.AsNoTracking()
            .Include(a => a.Department)
            .Include(a => a.AssignedToUser)
            .FirstOrDefaultAsync(a => a.ReportId == reportId && a.IsActive, ct);

        return assignment?.ToAssignmentResponse();
    }

    public async Task<IReadOnlyList<AssignmentResponse>> GetAssignmentHistoryAsync(
        int reportId,
        CancellationToken ct
    )
    {
        var assignments = await _context
            .Assignments.AsNoTracking()
            .Where(a => a.ReportId == reportId)
            .Include(a => a.Department)
            .Include(a => a.AssignedToUser)
            .OrderByDescending(a => a.AssignedAt)
            .ToListAsync(ct);

        return assignments.Select(a => a.ToAssignmentResponse()).ToList();
    }

    public async Task<AssignmentResponse> ReassignAsync(
        int reportId,
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken ct
    )
    {
        var report =
            await _reports.FindReportAsync(reportId, ct)
            ?? throw new NotFoundException("Raporti nuk u gjet.");

        if (report.Status is not (ReportStatus.Assigned or ReportStatus.InProgress))
            throw new BusinessRuleException(
                "Vetem raportet e caktuara ose ne progres mund te ricaktohen."
            );

        var currentAssignment =
            await _context.Assignments.FirstOrDefaultAsync(
                a => a.ReportId == reportId && a.IsActive,
                ct
            ) ?? throw new BusinessRuleException("Ky raport nuk ka caktim aktiv.");

        var (department, assignee) = await ValidateAssignmentAsync(request, assignedByUserId, ct);

        if (department.Id != currentAssignment.DepartmentId)
        {
            var actor = await _userManager.FindByIdAsync(assignedByUserId.ToString());

            if (actor is null || !await _userManager.IsInRoleAsync(actor, AppRoles.Admin))
                throw new UnauthorizedException(
                    "Vetem admini mund ta kaloje raportin ne departament tjeter."
                );
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        currentAssignment.IsActive = false;
        await _context.SaveChangesAsync(ct);

        var newAssignment = new Assignment
        {
            ReportId = reportId,
            DepartmentId = department.Id,
            AssignedToUserId = assignee.Id,
            AssignedAt = DateTime.UtcNow,
            DueAt = request.DueAt,
            IsActive = true,
            Department = department,
            AssignedToUser = assignee,
        };

        _context.Assignments.Add(newAssignment);
        await _context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);

        return AssignmentMappings.ToAssignmentResponse(newAssignment);
    }

    // Helper metodat
    private static DateTime? ToUtc(DateTime? v) =>
        v is null ? null
        : v.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)
        : v.Value.ToUniversalTime();

    private async Task<(
        Department Department,
        ApplicationUser AssignedUser
    )> ValidateAssignmentAsync(
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken cancellationToken
    )
    {
        if (request.DueAt.HasValue && request.DueAt.Value <= DateTime.UtcNow)
        {
            throw new BusinessRuleException("'Deadline' duhet te jete ne te ardhmen.");
        }

        var department = await _context.Departments.FirstOrDefaultAsync(
            d => d.Id == request.DepartmentId,
            cancellationToken
        );

        if (department is null)
        {
            throw new NotFoundException("Department nuk u gjet.");
        }
        var assignedUser = await _userManager.FindByIdAsync(request.AssignedToUserId.ToString());

        if (assignedUser is null)
            throw new NotFoundException("User i caktuar nuk u gjet.");

        var assignedUserRoles = await _userManager.GetRolesAsync(assignedUser);

        if (!assignedUserRoles.Contains(AppRoles.Staff))
            throw new BusinessRuleException("user-i i caktuar duhet te jete staff.");

        if (assignedUser.DepartmentId != request.DepartmentId)
            throw new BusinessRuleException(
                "User-i i caktuar duhet ti perket departamentit te zgjedhur"
            );

        var assigningUser = await _userManager.FindByIdAsync(assignedByUserId.ToString());

        if (assigningUser is null)
            throw new NotFoundException("User-i nuk u gjet.");

        var assigningUserRoles = await _userManager.GetRolesAsync(assigningUser);

        if (assigningUserRoles.Contains(AppRoles.Admin))
        {
            return (department, assignedUser);
        }

        if (assigningUserRoles.Contains(AppRoles.Staff))
        {
            if (assigningUser.DepartmentId != request.DepartmentId)
                throw new UnauthorizedException(
                    "Stafi mund te caktoj pune vetem per brenda departamentit te tyre"
                );

            return (department, assignedUser);
        }

        throw new UnauthorizedException("Nuk jeni te autorizuar.");
    }
}
