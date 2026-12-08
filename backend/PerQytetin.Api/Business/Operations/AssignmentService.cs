using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings.Operations;

namespace PerQytetin.Api.Business.Operations;

public class AssignmentService : IAssignmentService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly StatusTransitionPolicy _statusPolicy;

    public AssignmentService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        StatusTransitionPolicy statusPolicy
    )
    {
        _context = context;
        _userManager = userManager;
        _statusPolicy = statusPolicy;
    }

    public async Task<AssignmentResponse> AssignAsync(
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken ct
    )
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        var report = await _context.Reports.FirstOrDefaultAsync(r => r.Id == request.ReportId, ct);

        if (report is null)
            throw new NotFoundException("Report not found.");

        if (report.Status != ReportStatus.InReview)
            throw new InvalidOperationException(
                "Only reports currently under review can be assigned."
            );

        var hasActiveAssignment = await _context.Assignments.AnyAsync(
            a => a.ReportId == request.ReportId && a.IsActive,
            ct
        );

        if (hasActiveAssignment)
            throw new InvalidOperationException("This report already has an active assignment.");

        var (department, assignedUser) = await ValidateAssignmentAsync(
            request,
            assignedByUserId,
            ct
        );

        _statusPolicy.EnsureCanTransition(report.Status, ReportStatus.Assigned);

        var assignment = new Assignment
        {
            ReportId = report.Id,
            DepartmentId = department.Id,
            AssignedToUserId = assignedUser.Id,
            AssignedAt = DateTime.UtcNow,
            DueAt = request.DueAt,
            IsActive = true,
            Report = report,
            Department = department,
            AssignedToUser = assignedUser,
        };

        report.Status = ReportStatus.Assigned;

        var statusChange = new StatusChange
        {
            ReportId = report.Id,
            ChangedByUserId = assignedByUserId,
            FromStatus = ReportStatus.InReview,
            ToStatus = ReportStatus.Assigned,
            Note = "Report assigned.",
            ChangedAt = DateTime.UtcNow,
        };

        _context.Assignments.Add(assignment);
        _context.StatusChanges.Add(statusChange);

        await _context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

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
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        var report =
            await _context.Reports.FirstOrDefaultAsync(r => r.Id == reportId, ct)
            ?? throw new NotFoundException("Raporti nuk u gjet.");

        var currentAssignment =
            await _context.Assignments.FirstOrDefaultAsync(
                a => a.ReportId == reportId && a.IsActive,
                ct
            ) ?? throw new BusinessRuleException("Askujt nuk i eshte caktuar ky raport.");

        if (request.DueAt.HasValue && request.DueAt.Value <= DateTime.UtcNow)
            throw new BusinessRuleException("Due date duhet te jete ne te ardhmen .");

        var department =
            await _context.Departments.FirstOrDefaultAsync(d => d.Id == request.DepartmentId, ct)
            ?? throw new NotFoundException("Departamenti nuk u gjet.");

        var assignee =
            await _context.Users.FirstOrDefaultAsync(u => u.Id == request.AssignedToUserId, ct)
            ?? throw new NotFoundException("User-i i caktuar nuk u gjet");

        var assigneeRoles = await _userManager.GetRolesAsync(assignee);

        if (!assigneeRoles.Contains(AppRoles.Staff))
            throw new BusinessRuleException("Vetem user-et staff mund t'ju caktohet nje raport.");

        if (assignee.DepartmentId != request.DepartmentId)
            throw new BusinessRuleException("User-i i caktuar duhet t'i perket atij departamenti.");

        var actor =
            await _userManager.FindByIdAsync(assignedByUserId.ToString())
            ?? throw new NotFoundException("User-i i ri nuk u gjet.");

        var actorRoles = await _userManager.GetRolesAsync(actor);

        if (
            !actorRoles.Contains(AppRoles.Admin)
            && (
                !actorRoles.Contains(AppRoles.Staff)
                || actor.DepartmentId != currentAssignment.DepartmentId
            )
        )
            throw new BusinessRuleException("Nuk jeni te autorizuar.");

        if (actorRoles.Contains(AppRoles.Staff) && actor.DepartmentId != request.DepartmentId)
            throw new BusinessRuleException(
                "Stafi mund te caktoj raporte vetem per brenda departamentit te tyre"
            );

        currentAssignment.IsActive = false;

        var newAssignment = new Assignment
        {
            ReportId = reportId,
            DepartmentId = request.DepartmentId,
            AssignedToUserId = request.AssignedToUserId,
            AssignedAt = DateTime.UtcNow,
            DueAt = request.DueAt,
            IsActive = true,
        };

        _context.Assignments.Add(newAssignment);

        await _context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return newAssignment.ToAssignmentResponse();
    }

    // Helper metod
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
