using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Operations.Services;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings.Operations;

namespace PerQytetin.Api.Business.Operations;

public class OperationsFacade : IOperationsFacade
{
    private readonly IAssignmentService _assignments;
    private readonly IDepartmentService _departments;
    private readonly StatusService _statuses;

    public OperationsFacade(
        IDepartmentService departments,
        IAssignmentService assignments,
        StatusService statuses
    )
    {
        _assignments = assignments;
        _statuses = statuses;
        _departments = departments;
    }

    // Department
    public async Task<IReadOnlyList<DepartmentResponse>> GetAllDepartmentsAsync(
        CancellationToken ct
    )
    {
        return await _departments.GetAllAsync(ct);
    }

    public async Task<DepartmentResponse?> GetDepartmentByIdAsync(int id, CancellationToken ct)
    {
        return await _departments.GetByIdAsync(id, ct);
    }

    public async Task<DepartmentResponse> CreateDepartmentAsync(
        CreateDepartmentRequest request,
        CancellationToken ct
    )
    {
        return await _departments.CreateAsync(request, ct);
    }

    // Assignment
    public Task<AssignmentResponse> AssignAsync(
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken ct
    )
    {
        return _assignments.AssignAsync(request, assignedByUserId, ct);
    }

    public Task<StatusChangeResponse> ChangeStatusAsync(
        int reportId,
        StatusChangeRequest request,
        int changedByUserId,
        CancellationToken ct
    )
    {
        return _statuses.ChangeStatusAsync(reportId, request, changedByUserId, ct);
    }

    public Task<AssignmentResponse?> GetActiveAssignmentAsync(int reportId, CancellationToken ct)
    {
        return _assignments.GetActiveAssignmentAsync(reportId, ct);
    }

    public Task<IReadOnlyList<AssignmentResponse>> GetAssignmentHistoryAsync(
        int reportId,
        CancellationToken ct
    )
    {
        return _assignments.GetAssignmentHistoryAsync(reportId, ct);
    }

    public Task<AssignmentResponse> ReassignAsync(
        int reportId,
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken ct
    )
    {
        return _assignments.ReassignAsync(reportId, request, assignedByUserId, ct);
    }
}
