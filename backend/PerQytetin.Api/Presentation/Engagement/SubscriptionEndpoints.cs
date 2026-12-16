using System.Security.Claims;
using PerQytetin.Api.Business.Engagement;

namespace PerQytetin.Api.Presentation.Engagement;

public static class SubscriptionEndpoints
{
    public static IEndpointRouteBuilder MapSubscriptionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api").RequireAuthorization().WithTags("Abonimet");

        group.MapPost("/reports/{reportId:int}/subscription", SubscribeAsync);
        group.MapDelete("/reports/{reportId:int}/subscription", UnsubscribeAsync);
        group.MapGet("/reports/{reportId:int}/subscription", GetSubscriptionStatusAsync);
        group.MapGet("/subscriptions", GetMySubscriptionsAsync);

        return app;
    }

    private static async Task<IResult> SubscribeAsync(
        int reportId,
        ClaimsPrincipal user,
        IEngagementFacade facade,
        CancellationToken ct
    )
    {
        if (user.GetUserId() is not int userId)
        {
            return Results.Unauthorized();
        }

        return await facade.SubscribeAsync(userId, reportId, ct)
            ? Results.NoContent()
            : Results.NotFound(new { error = "ReportNotFound" });
    }

    private static async Task<IResult> UnsubscribeAsync(
        int reportId,
        ClaimsPrincipal user,
        IEngagementFacade facade,
        CancellationToken ct
    )
    {
        if (user.GetUserId() is not int userId)
        {
            return Results.Unauthorized();
        }

        await facade.UnsubscribeAsync(userId, reportId, ct);
        return Results.NoContent();
    }

    private static async Task<IResult> GetSubscriptionStatusAsync(
        int reportId,
        ClaimsPrincipal user,
        IEngagementFacade facade,
        CancellationToken ct
    )
    {
        if (user.GetUserId() is not int userId)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(new { subscribed = await facade.IsSubscribedAsync(userId, reportId, ct) });
    }

    private static async Task<IResult> GetMySubscriptionsAsync(
        ClaimsPrincipal user,
        IEngagementFacade facade,
        CancellationToken ct,
        int page = 1
    )
    {
        if (user.GetUserId() is not int userId)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(await facade.GetMySubscriptionsAsync(userId, page, ct));
    }
}
