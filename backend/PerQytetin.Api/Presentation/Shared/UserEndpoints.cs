using System.Text.RegularExpressions;
using PerQytetin.Api.Business.Shared;

namespace PerQytetin.Api.Presentation.Shared;

public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            UserService users,
            CancellationToken cancellationToken,
            int page = 1,
            int pageSize = 20) =>
            Results.Ok(await users.GetUsersAsync(page, pageSize, cancellationToken)));

        group.MapGet("/{id:int}", async (
            int id,
            UserService users,
            CancellationToken cancellationToken) =>
        {
            var user = await users.GetByIdAsync(id, cancellationToken);
            return user is null ? Results.NotFound() : Results.Ok(user);
        });

        group.MapGet("/by-email", async (
            string email,
            UserService users,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Results.BadRequest(new { error = "Email eshte i detyrueshem." });
            }

            var user = await users.GetByEmailAsync(email, cancellationToken);
            return user is null ? Results.NotFound() : Results.Ok(user);
        });
        
        return group;
    }

}