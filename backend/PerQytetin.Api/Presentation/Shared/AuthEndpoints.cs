using System.Security.Claims;
using PerQytetin.Api.Business.Shared;
using PerQytetin.Api.DTOs.Shared;

namespace PerQytetin.Api.Presentation.Shared;

public static class AuthEndpoints
{
    // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.routing.routegroupbuilder?view=aspnetcore-10.0
    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder group)
    {
        group
            .MapPost(
                "/register",
                async (RegisterRequest request, AuthService auth) =>
                {
                    var result = await auth.RegisterCitizenAsync(request);

                    return result.Succeeded
                        ? Results.Created("/api/auth/me", result.User)
                        : Results.BadRequest(new { errors = result.Errors });
                }
            )
            .AllowAnonymous();

        group
            .MapPost(
                "/login",
                async (LoginRequest request, AuthService auth) =>
                {
                    var result = await auth.LoginAsync(request);

                    return result.Succeeded
                        ? Results.Ok(result.User)
                        : Results.Json(
                            new { error = result.Errors[0] },
                            statusCode: StatusCodes.Status401Unauthorized
                        );
                }
            )
            .AllowAnonymous();

        group
            .MapPost(
                "/logout",
                async (AuthService auth) =>
                {
                    await auth.LogoutAsync();
                    return Results.NoContent();
                }
            )
            .RequireAuthorization();

        group
            .MapGet(
                "/me",
                async (ClaimsPrincipal principal, AuthService auth) =>
                {
                    var user = await auth.GetCurrentUserAsync(principal);

                    return user is null ? Results.Unauthorized() : Results.Ok(user);
                }
            )
            .RequireAuthorization();

        return group;
    }
}
