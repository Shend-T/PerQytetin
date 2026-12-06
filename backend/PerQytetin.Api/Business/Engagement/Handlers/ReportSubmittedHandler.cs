using PerQytetin.Api.Business.Shared.Events;

namespace PerQytetin.Api.Business.Engagement.Handlers;

/// <summary>
/// Vëzhguesi i ReportSubmitted (SAD 4.3.5): abonon raportuesin dhe i dërgon njoftimin
/// ReportReceived. Nuk ruan – ruan publikuesi (Raportimi).
/// </summary>
public class ReportSubmittedHandler : IDomainEventHandler<ReportSubmitted>
{
    private readonly SubscriptionService _subscriptions;
    private readonly NotificationService _notifications;

    public ReportSubmittedHandler(SubscriptionService subscriptions, NotificationService notifications)
    {
        _subscriptions = subscriptions;
        _notifications = notifications;
    }

    public async Task HandleAsync(ReportSubmitted domainEvent, CancellationToken ct = default)
    {
        await _subscriptions.EnsureSubscribedAsync(domainEvent.CitizenId, domainEvent.ReportId, ct);
        await _notifications.NotifyReporterAsync(domainEvent, ct);
    }
}
