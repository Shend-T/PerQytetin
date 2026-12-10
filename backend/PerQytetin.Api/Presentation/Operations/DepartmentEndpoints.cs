using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.Business.Operations.Services;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Presentation.Shared;

namespace PerQytetin.Api.Presentation.Operations;

public static class DepartmentEndpoints
{
    public static RouteGroupBuilder MapDepartmentEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", GetAllAsync).RequireAuthorization();

        group.MapGet("/{id:int}", GetByIdAsync).RequireAuthorization();

        group.MapPost("/", CreateAsync).RequireAuthorization(AppPolicies.Admin);

        return group;
    }

    private static async Task<IResult> GetAllAsync(IOperationsFacade facade, CancellationToken ct)
    {
        var departments = await facade.GetAllDepartmentsAsync(ct);
        return Results.Ok(departments);
    }

    private static async Task<IResult> GetByIdAsync(
        int id,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var department = await facade.GetDepartmentByIdAsync(id, ct);

        return department is null ? Results.NotFound() : Results.Ok(department);
    }

    private static async Task<IResult> CreateAsync(
        CreateDepartmentRequest request,
        IOperationsFacade facade,
        CancellationToken ct
    )
    {
        var department = await facade.CreateDepartmentAsync(request, ct);
        return Results.Created($"/api/departments/{department.Id}", department);
    }
}
