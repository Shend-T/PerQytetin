using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.DTOs.Shared;

namespace PerQytetin.Api.Business.Operations;

public interface IOperationsFacade
{
    // Status
    Task<StatusChangeResponse> ChangeStatusAsync(
        int reportId,
        StatusChangeRequest request,
        int changedByUserId,
        CancellationToken ct
    );

    Task<IReadOnlyList<StatusChangeResponse>> GetStatusHistoryAsync(
        int reportId,
        CancellationToken ct
    );

    // Department
    Task<IReadOnlyList<DepartmentResponse>> GetAllDepartmentsAsync(CancellationToken ct);

    Task<DepartmentResponse?> GetDepartmentByIdAsync(int id, CancellationToken ct);

    Task<DepartmentResponse> CreateDepartmentAsync(
        CreateDepartmentRequest request,
        CancellationToken ct
    );

    // Assignment
    Task<AssignmentResponse> AssignAsync(
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken ct
    );

    Task<AssignmentResponse> ReassignAsync(
        int reportId,
        AssignmentRequest request,
        int assignedByUserId,
        CancellationToken ct
    );

    Task<AssignmentResponse?> GetActiveAssignmentAsync(int reportId, CancellationToken ct);

    Task<IReadOnlyList<AssignmentResponse>> GetAssignmentHistoryAsync(
        int reportId,
        CancellationToken ct
    );

    // WorkNote
    Task<WorkNoteResponse> AddWorkNoteAsync(
        int reportId,
        WorkNoteRequest request,
        int authorId,
        CancellationToken ct
    );

    Task<IReadOnlyList<WorkNoteResponse>> GetWorkNotesAsync(int reportId, CancellationToken ct);

    // Queue
    Task<PagedResponse<QueueItemResponse>> GetQueueAsync(
        ReportStatus? status,
        int? categoryId,
        int page,
        int pageSize,
        CancellationToken ct
    );
}
