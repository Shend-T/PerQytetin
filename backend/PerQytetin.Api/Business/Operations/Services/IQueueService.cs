using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.DTOs.Shared;

namespace PerQytetin.Api.Business.Operations.Services;

public interface IQueueService
{
    Task<PagedResponse<QueueItemResponse>> GetQueueAsync(
        ReportStatus? status,
        int? categoryId,
        int page,
        int pageSize,
        CancellationToken ct
    );
}
