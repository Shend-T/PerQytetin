using PerQytetin.Api.Business.Engagement;

namespace PerQytetin.Api.Presentation.Engagement;

public static class DashboardEndpoints
{
    // TODO: zëvendësoji me AppRoles.Staff / AppRoles.Admin pasi të bashkohet branch-i i Shendit.
    private const string StaffRole = "Staff";
    private const string AdminRole = "Admin";

    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        // ENG-11..13; ENG-14: vetëm Staff dhe Admin (Citizen → 403, anonim → 401).
        app.MapGet("/api/dashboard", GetDashboardAsync)
            .RequireAuthorization(policy => policy.RequireRole(StaffRole, AdminRole))
            .WithTags("Paneli");

        return app;
    }

    private static async Task<IResult> GetDashboardAsync(IEngagementFacade facade, CancellationToken ct) =>
        Results.Ok(await facade.GetDashboardAsync(ct));
}
