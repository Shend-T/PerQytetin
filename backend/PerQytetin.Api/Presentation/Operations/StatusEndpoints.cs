using System.Security.Claims;
using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Presentation.Engagement;
using PerQytetin.Api.Presentation.Shared;

namespace PerQytetin.Api.Presentation.Operations;

public static class StatusEndpoints
{
    public static RouteGroupBuilder MapStatusEndpoints(this RouteGroupBuilder group)
    {
        group
            .MapPatch("/reports/{reportId:int}/status", ChangeStatusAsync)
            .RequireAuthorization(AppPolicies.StaffOrAdmin);

        group.MapGet("/reports/{reportId:int}/history", GetHistoryAsync).RequireAuthorization();

        return group;
    }

    private static async Task<IResult> ChangeStatusAsync(
        int reportId,
        StatusChangeRequest request,
        ClaimsPrincipal user,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var assignedByUserId))
            return Results.Unauthorized();

        var change = await facade.ChangeStatusAsync(reportId, request, assignedByUserId, ct);

        return Results.Ok(change);
    }

    private static async Task<IResult> GetHistoryAsync(
        int reportId,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var history = await facade.GetStatusHistoryAsync(reportId, ct);

        return Results.Ok(history);
    }
}
