using System.Security.Claims;
using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Presentation.Engagement;
using PerQytetin.Api.Presentation.Shared;

namespace PerQytetin.Api.Presentation.Operations;

public static class OperationsEndpoints
{
    public static RouteGroupBuilder MapOperationsEndpoints(this RouteGroupBuilder group)
    {
        group
            .MapPatch("/reports/{reportId:int}/status", ChangeStatusAsync)
            .RequireAuthorization(AppPolicies.StaffOrAdmin);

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
}
