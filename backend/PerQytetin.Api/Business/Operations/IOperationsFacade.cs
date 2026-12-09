using PerQytetin.Api.DTOs;
using PerQytetin.Api.DTOs.Operations;

namespace PerQytetin.Api.Business.Operations;

public interface IOperationsFacade
{
    Task<StatusChangeResponse> ChangeStatusAsync(
        int reportId,
        StatusChangeRequest request,
        int changedByUserId,
        CancellationToken ct
    );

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
}
