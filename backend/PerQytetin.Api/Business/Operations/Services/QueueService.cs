using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Engagement.Contracts;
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

    private readonly IReportCatalog _reports;

    public QueueService(IReportCatalog report)
    {
        _reports = report;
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
                "Rradha pranon vetem statuset 'Submitted' ose 'InReview'."
            );

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var statuses = status is null ? QueueStatuses : [status.Value];
        var result = await _reports.GetReportsByStatusAsync(
            statuses,
            categoryId,
            page,
            pageSize,
            ct
        );

        var items = result
            .Items.Select(r => new QueueItemResponse(
                r.Id,
                r.ReferenceCode,
                r.Title,
                r.CategoryName,
                r.Status,
                r.CreatedAt
            ))
            .ToList();

        return new PagedResponse<QueueItemResponse>(
            items,
            result.Page,
            result.PageSize,
            result.TotalCount
        );
    }
}
