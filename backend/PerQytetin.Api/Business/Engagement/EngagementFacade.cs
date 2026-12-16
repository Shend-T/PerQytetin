namespace PerQytetin.Api.Business.Engagement;

public interface IEngagementFacade
{
    Task<bool> SubscribeAsync(int userId, int reportId, CancellationToken ct = default);

    Task UnsubscribeAsync(int userId, int reportId, CancellationToken ct = default);

    Task<bool> IsSubscribedAsync(int userId, int reportId, CancellationToken ct = default);

    Task<PagedResult<SubscriptionDto>> GetMySubscriptionsAsync(int userId, int page, CancellationToken ct = default);

    Task<PagedResult<NotificationDto>> GetMyNotificationsAsync(int userId, int page, CancellationToken ct = default);

    Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default);

    Task<bool> MarkNotificationReadAsync(int notificationId, int userId, CancellationToken ct = default);

    Task<int> MarkAllReadAsync(int userId, CancellationToken ct = default);

    Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default);
}

public class EngagementFacade : IEngagementFacade
{
    private readonly SubscriptionService _subscriptions;
    private readonly NotificationService _notifications;
    private readonly DashboardService _dashboard;

    public EngagementFacade(
        SubscriptionService subscriptions,
        NotificationService notifications,
        DashboardService dashboard
    )
    {
        _subscriptions = subscriptions;
        _notifications = notifications;
        _dashboard = dashboard;
    }

    public Task<bool> SubscribeAsync(int userId, int reportId, CancellationToken ct = default) =>
        _subscriptions.SubscribeAsync(userId, reportId, ct);

    public Task UnsubscribeAsync(int userId, int reportId, CancellationToken ct = default) =>
        _subscriptions.UnsubscribeAsync(userId, reportId, ct);

    public Task<bool> IsSubscribedAsync(int userId, int reportId, CancellationToken ct = default) =>
        _subscriptions.IsSubscribedAsync(userId, reportId, ct);

    public Task<PagedResult<SubscriptionDto>> GetMySubscriptionsAsync(
        int userId,
        int page,
        CancellationToken ct = default
    ) => _subscriptions.GetForUserAsync(userId, page, ct);

    public Task<PagedResult<NotificationDto>> GetMyNotificationsAsync(
        int userId,
        int page,
        CancellationToken ct = default
    ) => _notifications.GetForUserAsync(userId, page, ct);

    public Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default) =>
        _notifications.GetUnreadCountAsync(userId, ct);

    public Task<bool> MarkNotificationReadAsync(int notificationId, int userId, CancellationToken ct = default) =>
        _notifications.MarkReadAsync(notificationId, userId, ct);

    public Task<int> MarkAllReadAsync(int userId, CancellationToken ct = default) =>
        _notifications.MarkAllReadAsync(userId, ct);

    public Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default) =>
        _dashboard.BuildDashboardAsync(ct);
}
