using PerQytetin.Api.Business.Reporting;
using PerQytetin.Api.DTOs.Reporting;
using PerQytetin.Api.Presentation.Shared;

namespace PerQytetin.Api.Presentation.Reporting;

public static class CategoryEndpoints
{
    public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/categories").WithTags("Categories");

        group.MapGet("/", GetActiveAsync);
        group.MapGet("/{id:int}", GetByIdAsync);
        group.MapPost("/", CreateAsync).RequireAuthorization(AppPolicies.Admin);

        return app;
    }

    private static async Task<IResult> GetActiveAsync(
        CategoryService service,
        CancellationToken cancellationToken
    ) => Results.Ok(await service.GetActiveAsync(cancellationToken));

    private static async Task<IResult> GetByIdAsync(
        int id,
        CategoryService service,
        CancellationToken cancellationToken
    )
    {
        var category = await service.GetByIdAsync(id, cancellationToken);
        return category is null ? Results.NotFound() : Results.Ok(category);
    }

    private static async Task<IResult> CreateAsync(
        CreateCategoryRequest request,
        CategoryService service,
        CancellationToken cancellationToken
    )
    {
        var category = await service.CreateAsync(request, cancellationToken);
        return Results.Created($"/api/categories/{category.Id}", category);
    }
}
