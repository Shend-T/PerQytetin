using PerQytetin.Api.DTOs.Operations;

namespace PerQytetin.Api.Business.Operations.Services;

public interface IDepartmentService
{
    Task<IReadOnlyList<DepartmentResponse>> GetAllAsync(CancellationToken ct);

    Task<DepartmentResponse?> GetByIdAsync(int id, CancellationToken ct);

    Task<DepartmentResponse> CreateAsync(CreateDepartmentRequest request, CancellationToken ct);
}
