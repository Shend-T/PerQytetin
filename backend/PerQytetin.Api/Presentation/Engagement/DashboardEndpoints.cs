using PerQytetin.Api.Business.Engagement;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Presentation.Engagement;

public static class DashboardEndpoints
{
    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        // ENG-11..13; ENG-14: vetëm Staff dhe Admin (Citizen → 403, anonim → 401).
        app.MapGet("/api/dashboard", GetDashboardAsync)
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Staff, AppRoles.Admin))
            .WithTags("Paneli");

        return app;
    }

    private static async Task<IResult> GetDashboardAsync(IEngagementFacade facade, CancellationToken ct) =>
        Results.Ok(await facade.GetDashboardAsync(ct));
}
