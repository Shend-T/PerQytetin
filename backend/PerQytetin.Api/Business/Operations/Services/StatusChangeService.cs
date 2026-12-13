using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Business.Operations.Policies;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Operations.Services;

public class StatusChangeService
{
    private readonly AppDbContext _db;
    private readonly StatusTransitionPolicy _policy;
    private readonly IDomainEventDispatcher _events;
    private readonly IReportCatalog _reports;

    public StatusChangeService(
        AppDbContext db,
        StatusTransitionPolicy policy,
        IDomainEventDispatcher events,
        IReportCatalog reports
    )
    {
        _db = db;
        _policy = policy;
        _events = events;
        _reports = reports;
    }

    public async Task<StatusChange> ApplyAsync(
        ReportSnapshot report,
        ReportStatus target,
        int changedByUserId,
        string? note,
        CancellationToken ct
    )
    {
        var from = report.Status;
        _policy.EnsureCanTransition(from, target);

        var changedAt = DateTime.UtcNow;
        await _reports.SetStatusAsync(report.Id, target, ct);

        var change = new StatusChange
        {
            ReportId = report.Id,
            ChangedByUserId = changedByUserId,
            FromStatus = from,
            ToStatus = target,
            Note = note,
            ChangedAt = changedAt,
        };
        _db.StatusChanges.Add(change);

        await _events.DispatchAsync(
            new ReportStatusChanged(
                report.Id,
                report.ReferenceCode,
                from,
                target,
                changedByUserId,
                changedAt,
                note
            ),
            ct
        );

        return change;
    }
}
