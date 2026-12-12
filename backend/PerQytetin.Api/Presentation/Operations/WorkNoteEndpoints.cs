using System.Security.Claims;
using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Presentation.Engagement;
using PerQytetin.Api.Presentation.Shared;

namespace PerQytetin.Api.Presentation.Operations;

public static class WorkNoteEndpoints
{
    public static RouteGroupBuilder MapWorkNoteEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/{reportId:int}", AddAsync).RequireAuthorization(AppPolicies.StaffOrAdmin);

        group
            .MapGet("/{reportId:int}", GetByReportAsync)
            .RequireAuthorization(AppPolicies.StaffOrAdmin);

        return group;
    }

    private static async Task<IResult> AddAsync(
        int reportId,
        WorkNoteRequest request,
        ClaimsPrincipal user,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var assignedByUserId))
            return Results.Unauthorized();

        var note = await facade.AddWorkNoteAsync(reportId, request, assignedByUserId, ct);

        return Results.Created($"/api/work-notes/{reportId}", note);
    }

    private static async Task<IResult> GetByReportAsync(
        int reportId,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var notes = await facade.GetWorkNotesAsync(reportId, ct);

        return Results.Ok(notes);
    }
}
