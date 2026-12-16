using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Engagement;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Engagement;

public class NotificationService
{
    public const int PageSize = 20;
    private const int MaxMessageLength = 500;

    private readonly AppDbContext _db;

    public NotificationService(AppDbContext db)
    {
        _db = db;
    }

    // Pa SaveChangesAsync – thirret nga ReportSubmittedHandler.
    public async Task NotifyReporterAsync(ReportSubmitted e, CancellationToken ct = default)
    {
        var exists =
            _db.Notifications.Local.Any(n => IsReceivedFor(n, e))
            || await _db.Notifications.AnyAsync(
                n =>
                    n.UserId == e.CitizenId
                    && n.ReportId == e.ReportId
                    && n.Type == NotificationType.ReportReceived,
                ct
            );

        if (exists)
        {
            return;
        }

        _db.Notifications.Add(
            new Notification
            {
                UserId = e.CitizenId,
                ReportId = e.ReportId,
                Type = NotificationType.ReportReceived,
                Message = Truncate($"Raporti {e.ReferenceCode} u pranua me sukses."),
            }
        );
    }

    // Pa SaveChangesAsync – thirret nga ReportStatusChangedHandler.
    public async Task<int> NotifySubscribersAsync(ReportStatusChanged e, CancellationToken ct = default)
    {
        var subscriberIds = await _db
            .Subscriptions.Where(s => s.ReportId == e.ReportId && s.UserId != e.ChangedByUserId)
            .Select(s => s.UserId)
            .Distinct()
            .ToListAsync(ct);

        var message = BuildStatusMessage(e);

        foreach (var userId in subscriberIds)
        {
            _db.Notifications.Add(
                new Notification
                {
                    UserId = userId,
                    ReportId = e.ReportId,
                    Type = NotificationType.StatusChanged,
                    Message = message,
                }
            );
        }

        return subscriberIds.Count;
    }

    public async Task<PagedResult<NotificationDto>> GetForUserAsync(
        int userId,
        int page,
        CancellationToken ct = default
    )
    {
        page = Math.Max(page, 1);

        var query = _db.Notifications.AsNoTracking().Where(n => n.UserId == userId);
        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(n => new NotificationDto(
                n.Id,
                n.ReportId,
                n.Report.ReferenceCode,
                n.Type,
                n.Message,
                n.IsRead,
                n.CreatedAt
            ))
            .ToListAsync(ct);

        return new PagedResult<NotificationDto>(items, page, PageSize, total);
    }

    public Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default) =>
        _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead, ct);

    public async Task<bool> MarkReadAsync(int notificationId, int userId, CancellationToken ct = default)
    {
        var notification = await _db.Notifications.FirstOrDefaultAsync(
            n => n.Id == notificationId && n.UserId == userId,
            ct
        );

        if (notification is null)
        {
            return false;
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            await _db.SaveChangesAsync(ct);
        }

        return true;
    }

    public async Task<int> MarkAllReadAsync(int userId, CancellationToken ct = default)
    {
        var unread = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync(ct);

        foreach (var notification in unread)
        {
            notification.IsRead = true;
        }

        await _db.SaveChangesAsync(ct);
        return unread.Count;
    }

    private static bool IsReceivedFor(Notification n, ReportSubmitted e) =>
        n.UserId == e.CitizenId && n.ReportId == e.ReportId && n.Type == NotificationType.ReportReceived;

    private static string BuildStatusMessage(ReportStatusChanged e)
    {
        var message = $"Statusi i raportit {e.ReferenceCode} ndryshoi në: {ToAlbanian(e.ToStatus)}.";

        if (!string.IsNullOrWhiteSpace(e.PublicNote))
        {
            message += $" Shënim: {e.PublicNote}";
        }

        return Truncate(message);
    }

    private static string ToAlbanian(ReportStatus status) =>
        status switch
        {
            ReportStatus.Submitted => "Dorëzuar",
            ReportStatus.InReview => "Në shqyrtim",
            ReportStatus.Assigned => "Caktuar",
            ReportStatus.InProgress => "Në punë",
            ReportStatus.Resolved => "Zgjidhur",
            ReportStatus.Rejected => "Refuzuar",
            _ => status.ToString(),
        };

    private static string Truncate(string text) =>
        text.Length <= MaxMessageLength ? text : text[..MaxMessageLength];
}
