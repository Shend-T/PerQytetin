using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.DTOs.Shared;
using PerQytetin.Api.Exceptions;

namespace PerQytetin.Api.Business.Operations.Services;

public class QueueService : IQueueService
{
    public const int MaxPageSize = 50;

    private static readonly ReportStatus[] QueueStatuses =
    [
        ReportStatus.Submitted,
        ReportStatus.InReview,
    ];

    private readonly AppDbContext _db;

    public QueueService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResponse<QueueItemResponse>> GetQueueAsync(
        ReportStatus? status,
        int? categoryId,
        int page,
        int pageSize,
        CancellationToken ct
    )
    {
        if (status is not null && !QueueStatuses.Contains(status.Value))
            throw new BusinessRuleException(
                "Rrjedha pranon vetem statuset 'Submitted' ose 'InReview'."
            );

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _db.Reports.AsNoTracking().Where(r => QueueStatuses.Contains(r.Status));

        if (status is not null)
            query = query.Where(r => r.Status == status.Value);

        if (categoryId is not null)
            query = query.Where(r => r.CategoryId == categoryId.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(r => r.CreatedAt)
            .ThenBy(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new QueueItemResponse(
                r.Id,
                r.ReferenceCode,
                r.Title,
                r.Category.Name,
                r.Status,
                r.CreatedAt
            ))
            .ToListAsync(ct);

        return new PagedResponse<QueueItemResponse>(items, page, pageSize, totalCount);
    }
}
