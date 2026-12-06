using PerQytetin.Api.Business.Shared.Events;

namespace PerQytetin.Api.Business.Engagement.Handlers;

/// <summary>
/// Vëzhguesi i ReportStatusChanged (SAD 4.3.2, skenari C2): krijon saktësisht një njoftim
/// për çdo abonent, përveç autorit. Nuk ruan – ruan publikuesi (Shqyrtimi).
/// </summary>
public class ReportStatusChangedHandler : IDomainEventHandler<ReportStatusChanged>
{
    private readonly NotificationService _notifications;

    public ReportStatusChangedHandler(NotificationService notifications)
    {
        _notifications = notifications;
    }

    public Task HandleAsync(ReportStatusChanged domainEvent, CancellationToken ct = default) =>
        _notifications.NotifySubscribersAsync(domainEvent, ct);
}
