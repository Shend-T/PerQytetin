using PerQytetin.Api.DTOs.Operations;

namespace PerQytetin.Api.Business.Operations.Services;

public interface IAssignmentService
{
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
