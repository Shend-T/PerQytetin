using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Engagement;

namespace PerQytetin.Api.Business.Engagement;

public class SubscriptionService
{
    public const int PageSize = 20;

    private readonly AppDbContext _db;
    private readonly IReportCatalog _reportCatalog;

    public SubscriptionService(AppDbContext db, IReportCatalog reportCatalog)
    {
        _db = db;
        _reportCatalog = reportCatalog;
    }

    /// <summary>
    /// ENG-02: abonimi manual në një raport publik. Idempotent.
    /// </summary>
    /// <returns>false kur raporti nuk ekziston ose nuk është publik (→ 404 ReportNotFound).</returns>
    public async Task<bool> SubscribeAsync(int userId, int reportId, CancellationToken ct = default)
    {
        if (!await _reportCatalog.IsPublicAsync(reportId, ct))
        {
            return false;
        }

        await EnsureSubscribedAsync(userId, reportId, ct);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>
    /// ENG-01: siguron që ekziston një abonim për (user, report). Idempotent.
    /// Përdoret nga ReportSubmittedHandler, prandaj NUK thërret SaveChangesAsync.
    /// </summary>
    public async Task EnsureSubscribedAsync(int userId, int reportId, CancellationToken ct = default)
    {
        var exists =
            _db.Subscriptions.Local.Any(s => s.UserId == userId && s.ReportId == reportId)
            || await _db.Subscriptions.AnyAsync(s => s.UserId == userId && s.ReportId == reportId, ct);

        if (!exists)
        {
            _db.Subscriptions.Add(new Subscription { UserId = userId, ReportId = reportId });
        }
    }

    /// <summary>
    /// ENG-03: çabonimi. Idempotent; njoftimet ekzistuese mbeten.
    /// </summary>
    public async Task UnsubscribeAsync(int userId, int reportId, CancellationToken ct = default)
    {
        var subscription = await _db.Subscriptions.FirstOrDefaultAsync(
            s => s.UserId == userId && s.ReportId == reportId,
            ct
        );

        if (subscription is null)
        {
            return;
        }

        _db.Subscriptions.Remove(subscription);
        await _db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// ENG-04: abonimet e përdoruesit, më të rejat në fillim, 20 për faqe.
    /// </summary>
    public async Task<PagedResult<SubscriptionDto>> GetForUserAsync(
        int userId,
        int page,
        CancellationToken ct = default
    )
    {
        page = Math.Max(page, 1);

        var query = _db.Subscriptions.AsNoTracking().Where(s => s.UserId == userId);
        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(s => new SubscriptionDto(s.ReportId, s.Report.Status, s.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<SubscriptionDto>(items, page, PageSize, total);
    }
}
