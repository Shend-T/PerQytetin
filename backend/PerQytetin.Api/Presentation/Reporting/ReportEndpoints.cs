using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using PerQytetin.Api.Business.Reporting;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Reporting;
using PerQytetin.Api.Presentation.Shared;

namespace PerQytetin.Api.Presentation.Reporting;

public static class ReportEndpoints
{
    public static IEndpointRouteBuilder MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var reports = app.MapGroup("/api/reports").WithTags("Reports");

        reports.MapPost("/", SubmitReportAsync)
            .RequireAuthorization(AppPolicies.Citizen)
            .DisableAntiforgery();
        reports.MapGet("/", GetPublicReportsAsync);
        reports.MapGet("/{referenceCode}", GetReportDetailsAsync);

        app.MapGroup("/api/my-reports")
            .WithTags("Reports")
            .RequireAuthorization(AppPolicies.Citizen)
            .MapGet("/", GetMyReportsAsync);

        app.MapGroup("/api/categories")
            .WithTags("Categories")
            .MapGet("/", GetActiveCategoriesAsync);

        return app;
    }

    private static async Task<IResult> SubmitReportAsync(
        [FromForm] SubmitReportRequest request,
        [FromForm] IFormFile photo,
        ClaimsPrincipal user,
        ReportService service,
        CancellationToken cancellationToken
    )
    {
        if (GetUserId(user) is not int userId)
        {
            return Results.Unauthorized();
        }

        var result = await service.SubmitReportAsync(request, userId, photo, cancellationToken);
        return Results.Created($"/api/reports/{result.ReferenceCode}", result);
    }

    private static async Task<IResult> GetPublicReportsAsync(
        ReportService service,
        CancellationToken cancellationToken,
        int? categoryId = null,
        ReportStatus? status = null,
        int page = 1
    ) =>
        Results.Ok(await service.GetPublicReportsAsync(categoryId, status, page, cancellationToken));

    private static async Task<IResult> GetReportDetailsAsync(
        string referenceCode,
        ClaimsPrincipal user,
        ReportService service,
        CancellationToken cancellationToken
    ) =>
        Results.Ok(await service.GetReportDetailsAsync(referenceCode, GetUserId(user), cancellationToken));

    private static async Task<IResult> GetMyReportsAsync(
        ClaimsPrincipal user,
        ReportService service,
        CancellationToken cancellationToken,
        int page = 1
    )
    {
        if (GetUserId(user) is not int userId)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(await service.GetMyReportsAsync(userId, page, cancellationToken));
    }

    private static async Task<IResult> GetActiveCategoriesAsync(
        ReportService service,
        CancellationToken cancellationToken
    ) => Results.Ok(await service.GetActiveCategoriesAsync(cancellationToken));

    private static int? GetUserId(ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ? userId : null;
}
