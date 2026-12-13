using System.Security.Claims;
using PerQytetin.Api.Business.Engagement;

namespace PerQytetin.Api.Presentation.Engagement;

public static class NotificationEndpoints
{
    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/notifications").RequireAuthorization().WithTags("Njoftimet");

        group.MapGet("", GetMyNotificationsAsync);
        group.MapGet("/unread-count", GetUnreadCountAsync);
        group.MapPatch("/{notificationId:int}/read", MarkNotificationReadAsync);
        group.MapPatch("/read-all", MarkAllReadAsync);

        return app;
    }

    private static async Task<IResult> GetMyNotificationsAsync(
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

        return Results.Ok(await facade.GetMyNotificationsAsync(userId, page, ct));
    }

    private static async Task<IResult> GetUnreadCountAsync(
        ClaimsPrincipal user,
        IEngagementFacade facade,
        CancellationToken ct
    )
    {
        if (user.GetUserId() is not int userId)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(new { count = await facade.GetUnreadCountAsync(userId, ct) });
    }

    private static async Task<IResult> MarkNotificationReadAsync(
        int notificationId,
        ClaimsPrincipal user,
        IEngagementFacade facade,
        CancellationToken ct
    )
    {
        if (user.GetUserId() is not int userId)
        {
            return Results.Unauthorized();
        }

        // 404 edhe për njoftimin e tjetërkujt, që të mos zbulohet se ekziston.
        return await facade.MarkNotificationReadAsync(notificationId, userId, ct)
            ? Results.NoContent()
            : Results.NotFound(new { error = "NotificationNotFound" });
    }

    private static async Task<IResult> MarkAllReadAsync(
        ClaimsPrincipal user,
        IEngagementFacade facade,
        CancellationToken ct
    )
    {
        if (user.GetUserId() is not int userId)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(new { marked = await facade.MarkAllReadAsync(userId, ct) });
    }
}
