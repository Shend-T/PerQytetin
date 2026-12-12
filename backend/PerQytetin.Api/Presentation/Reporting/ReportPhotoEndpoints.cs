using System.Security.Claims;
using PerQytetin.Api.Business.Reporting;

namespace PerQytetin.Api.Presentation.Reporting;

public static class ReportPhotoEndpoints
{
    public static IEndpointRouteBuilder MapReportPhotoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/report-photos")
            .WithTags("Report Photos")
            .MapGet("/{id:int}", GetByIdAsync);
        app.MapGroup("/api/report-photos")
            .WithTags("Report Photos")
            .MapDelete("/{id:int}", DeleteAsync)
            .RequireAuthorization();

        app.MapGroup("/api/reports")
            .WithTags("Reports")
            .MapGet("/{reportId:int}/photo", GetByReportIdAsync);

        return app;
    }

    private static async Task<IResult> GetByIdAsync(
        int id,
        ClaimsPrincipal user,
        ReportPhotoService service,
        CancellationToken cancellationToken
    ) => Results.Ok(await service.GetByIdAsync(id, GetUserId(user), cancellationToken));

    private static async Task<IResult> GetByReportIdAsync(
        int reportId,
        ClaimsPrincipal user,
        ReportPhotoService service,
        CancellationToken cancellationToken
    ) => Results.Ok(await service.GetByReportIdAsync(reportId, GetUserId(user), cancellationToken));

    private static async Task<IResult> DeleteAsync(
        int id,
        ClaimsPrincipal user,
        ReportPhotoService service,
        CancellationToken cancellationToken
    )
    {
        if (GetUserId(user) is not int userId)
        {
            return Results.Unauthorized();
        }

        var roles = user.FindAll(ClaimTypes.Role).Select(role => role.Value).ToList();
        await service.DeleteAsync(id, userId, roles, cancellationToken);
        return Results.NoContent();
    }

    private static int? GetUserId(ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ? userId : null;
}
