using System.Security.Claims;
using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Presentation.Shared;

namespace PerQytetin.Api.Presentation.Operations;

public static class AssignmentEndpoints
{
    public static RouteGroupBuilder MapAssignmentEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/assign", AssignAsync).RequireAuthorization(AppPolicies.StaffOrAdmin);

        group
            .MapGet("/{reportId:int}/active", GetActiveAssignmentAsync)
            .RequireAuthorization(AppPolicies.StaffOrAdmin);

        group
            .MapGet("/{reportId:int}/history", GetAssignmentHistoryAsync)
            .RequireAuthorization(AppPolicies.StaffOrAdmin);

        group
            .MapPost("/{reportId:int}/reassign", ReassignAsync)
            .RequireAuthorization(AppPolicies.StaffOrAdmin);

        return group;
    }

    private static async Task<IResult> AssignAsync(
        AssignmentRequest request,
        ClaimsPrincipal user,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var assignedByUserId))
            return Results.Unauthorized();

        var assignment = await facade.AssignAsync(request, assignedByUserId, ct);

        return Results.Created($"/api/assignments/{assignment.ReportId}/active", assignment);
    }

    private static async Task<IResult> GetActiveAssignmentAsync(
        int reportId,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var assignment = await facade.GetActiveAssignmentAsync(reportId, ct);

        return assignment is null ? Results.NotFound() : Results.Ok(assignment);
    }

    private static async Task<IResult> GetAssignmentHistoryAsync(
        int reportId,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var history = await facade.GetAssignmentHistoryAsync(reportId, ct);

        return Results.Ok(history);
    }

    private static async Task<IResult> ReassignAsync(
        int reportId,
        AssignmentRequest request,
        ClaimsPrincipal user,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var assignedByUserId))
            return Results.Unauthorized();

        var assignment = await facade.ReassignAsync(reportId, request, assignedByUserId, ct);

        return Results.Ok(assignment);
    }
}
