using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.Presentation.Shared;

namespace PerQytetin.Api.Presentation.Operations;

public static class QueueEndpoints
{
    public static RouteGroupBuilder MapQueueEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", GetQueueAsync).RequireAuthorization(AppPolicies.StaffOrAdmin);
        return group;
    }

    private static async Task<IResult> GetQueueAsync(
        IOperationsFacade facade,
        CancellationToken ct,
        ReportStatus? status = null,
        int? categoryId = null,
        int page = 1,
        int pageSize = 20
    )
    {
        var queue = await facade.GetQueueAsync(status, categoryId, page, pageSize, ct);
        return Results.Ok(queue);
    }
}
