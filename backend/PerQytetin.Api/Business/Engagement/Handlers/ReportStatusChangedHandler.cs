using PerQytetin.Api.Business.Shared.Events;

namespace PerQytetin.Api.Business.Engagement.Handlers;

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
