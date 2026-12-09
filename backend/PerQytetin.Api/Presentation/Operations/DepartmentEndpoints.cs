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

    private static async Task<IResult> GetAllAsync(
        IDepartmentService departmentService,
        CancellationToken ct
    )
    {
        var departments = await departmentService.GetAllAsync(ct);
        return Results.Ok(departments);
    }

    private static async Task<IResult> GetByIdAsync(
        int id,
        IDepartmentService departmentService,
        CancellationToken ct
    )
    {
        var department = await departmentService.GetByIdAsync(id, ct);

        return department is null ? Results.NotFound() : Results.Ok(department);
    }

    private static async Task<IResult> CreateAsync(
        CreateDepartmentRequest request,
        IDepartmentService departmentService,
        CancellationToken ct
    )
    {
        var department = await departmentService.CreateAsync(request, ct);
        return Results.Created($"/api/departments/{department.Id}", department);
    }
}
