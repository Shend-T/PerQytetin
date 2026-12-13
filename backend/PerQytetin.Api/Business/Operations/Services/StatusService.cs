using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings.Operations;

namespace PerQytetin.Api.Business.Operations.Services;

public class StatusService
{
    private readonly AppDbContext _db;
    private readonly StatusChangeService _statusChanges;
    private readonly IReportCatalog _reports;

    public StatusService(AppDbContext db, StatusChangeService statusChanges, IReportCatalog reports)
    {
        _db = db;
        _statusChanges = statusChanges;
        _reports = reports;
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
                "Statusi 'Assigned' vendoset permes caktimit te nje raporti."
            );

        var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

        if (note is { Length: > 200 })
            throw new BusinessRuleException("Shenimi nuk mund t'ket me shume se 200 karaktere.");

        var report =
            await _reports.FindReportAsync(reportId, ct)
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
            var activeAssignments = await _db
                .Assignments.Where(a => a.ReportId == report.Id && a.IsActive)
                .ToListAsync(ct);

            foreach (var assignment in activeAssignments)
                assignment.IsActive = false;
        }

        await _db.SaveChangesAsync(ct);

        return change.ToStatusChangeResponse();
    }

    public async Task<IReadOnlyList<StatusChangeResponse>> GetHistoryAsync(
        int reportId,
        CancellationToken ct
    )
    {
        _ =
            await _reports.FindReportAsync(reportId, ct)
            ?? throw new NotFoundException("Raporti nuk u gjet.");

        var changes = await _db
            .StatusChanges.AsNoTracking()
            .Where(c => c.ReportId == reportId)
            .OrderBy(c => c.ChangedAt)
            .ThenBy(c => c.Id)
            .ToListAsync(ct);

        return changes.Select(c => c.ToStatusChangeResponse()).ToList();
    }
}
