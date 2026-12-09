using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings.Operations;

namespace PerQytetin.Api.Business.Operations;

public class OperationsFacade : IOperationsFacade
{
    private readonly AppDbContext _db;
    private readonly StatusChangeService _statusChanges;
    private readonly IAssignmentService _assignments;

    public OperationsFacade(
        AppDbContext db,
        StatusChangeService statusChanges,
        IAssignmentService assignments
    )
    {
        _db = db;
        _statusChanges = statusChanges;
        _assignments = assignments;
    }

    public Task<AssignmentResponse> AssignAsync(
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken ct
    )
    {
        return _assignments.AssignAsync(request, assignedByUserId, ct);
    }

    public async Task<StatusChangeResponse> ChangeStatusAsync(
        int reportId,
        StatusChangeRequest request,
        int changedByUserId,
        CancellationToken ct
    )
    {
        if (request.Status == ReportStatus.Assigned)
            throw new BusinessRuleException(
                "Statusi 'Assigned' vendoset vetëm përmes caktimit të raportit."
            );

        var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        if (note is { Length: > 200 })
            throw new BusinessRuleException("Shenimi nuk mund t'ket me shume se 200 karaktere.");

        var report =
            await _db.Reports.FirstOrDefaultAsync(r => r.Id == reportId, ct)
            ?? throw new NotFoundException("Raporti nuk u gjet.");

        var change = await _statusChanges.ApplyAsync(
            report,
            request.Status,
            changedByUserId,
            note,
            ct
        );

        if (request.Status == ReportStatus.Rejected)
        {
            var active = await _db
                .Assignments.Where(a => a.ReportId == report.Id && a.IsActive)
                .ToListAsync(ct);

            foreach (var assignment in active)
                assignment.IsActive = false;
        }

        await _db.SaveChangesAsync(ct);

        return change.ToStatusChangeResponse();
    }

    public Task<AssignmentResponse?> GetActiveAssignmentAsync(int reportId, CancellationToken ct)
    {
        return _assignments.GetActiveAssignmentAsync(reportId, ct);
    }

    public Task<IReadOnlyList<AssignmentResponse>> GetAssignmentHistoryAsync(
        int reportId,
        CancellationToken ct
    )
    {
        return _assignments.GetAssignmentHistoryAsync(reportId, ct);
    }

    public Task<AssignmentResponse> ReassignAsync(
        int reportId,
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken ct
    )
    {
        return _assignments.ReassignAsync(reportId, request, assignedByUserId, ct);
    }
}
