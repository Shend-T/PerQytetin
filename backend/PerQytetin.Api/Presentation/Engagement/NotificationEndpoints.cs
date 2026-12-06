using System.Security.Claims;
using PerQytetin.Api.Business.Engagement;

namespace PerQytetin.Api.Presentation.Engagement;

public static class NotificationEndpoints
{
    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/notifications").RequireAuthorization().WithTags("Njoftimet");

        group.MapGet("", GetMyNotificationsAsync); // ENG-06
        group.MapGet("/unread-count", GetUnreadCountAsync); // ENG-07
        group.MapPatch("/{notificationId:int}/read", MarkNotificationReadAsync); // ENG-08, ENG-10
        group.MapPatch("/read-all", MarkAllReadAsync); // ENG-09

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

        // ENG-10: 404 edhe kur njoftimi i përket tjetërkujt – nuk zbulojmë që ekziston.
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
