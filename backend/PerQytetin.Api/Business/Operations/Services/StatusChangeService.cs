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

    public StatusChangeService(
        AppDbContext db,
        StatusTransitionPolicy policy,
        IDomainEventDispatcher events
    )
    {
        _db = db;
        _policy = policy;
        _events = events;
    }

    public async Task<StatusChange> ApplyAsync(
        Report report,
        ReportStatus target,
        int changedByUserId,
        string? note,
        CancellationToken ct = default
    )
    {
        var from = report.Status;
        _policy.EnsureCanTransition(from, target);

        var changedAt = DateTime.UtcNow;
        report.Status = target;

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
