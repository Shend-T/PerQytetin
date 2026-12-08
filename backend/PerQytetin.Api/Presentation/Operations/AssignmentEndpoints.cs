using System.Security.Claims;
using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs;

namespace PerQytetin.Api.Presentation.Operations;

public static class AssignmentEndpoints
{
    public static RouteGroupBuilder MapAssignmentEndpoints(this RouteGroupBuilder group)
    {
        group
            .MapPost("/assign", AssignAsync)
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Staff, AppRoles.Admin));

        group.MapGet("/{reportId:int}/active", GetActiveAssignmentAsync).RequireAuthorization();

        group.MapGet("/{reportId:int}/history", GetAssignmentHistoryAsync).RequireAuthorization();

        group
            .MapPost("/{reportId:int}/reassign", ReassignAsync)
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Staff, AppRoles.Admin));

        return group;
    }

    private static async Task<IResult> AssignAsync(
        AssignmentRequest request,
        ClaimsPrincipal user,
        IAssignmentService assignmentService,
        CancellationToken ct
    )
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var assignedByUserId))
        {
            return Results.Unauthorized();
        }

        var assignment = await assignmentService.AssignAsync(request, assignedByUserId, ct);

        return Results.Json(assignment, statusCode: StatusCodes.Status201Created);
    }

    private static async Task<IResult> GetActiveAssignmentAsync(
        int reportId,
        IAssignmentService assignmentService,
        CancellationToken ct
    )
    {
        var assignment = await assignmentService.GetActiveAssignmentAsync(reportId, ct);

        return assignment is null ? Results.NotFound() : Results.Ok(assignment);
    }

    private static async Task<IResult> GetAssignmentHistoryAsync(
        int reportId,
        IAssignmentService assignmentService,
        CancellationToken ct
    )
    {
        var history = await assignmentService.GetAssignmentHistoryAsync(reportId, ct);

        return Results.Ok(history);
    }

    private static async Task<IResult> ReassignAsync(
        int reportId,
        AssignmentRequest request,
        ClaimsPrincipal user,
        IAssignmentService assignmentService,
        CancellationToken ct
    )
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var assignedByUserId))
            return Results.Unauthorized();

        var assignment = await assignmentService.ReassignAsync(
            reportId,
            request,
            assignedByUserId,
            ct
        );

        return Results.Ok(assignment);
    }
}
