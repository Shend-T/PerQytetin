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
}
