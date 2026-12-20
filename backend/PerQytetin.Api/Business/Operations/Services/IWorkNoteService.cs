using PerQytetin.Api.DTOs.Operations;

namespace PerQytetin.Api.Business.Operations.Services;

public interface IWorkNoteService
{
    Task<WorkNoteResponse> CreateAsync(
        int reportId,
        WorkNoteRequest request,
        int authorId,
        CancellationToken ct
    );

    Task<IReadOnlyList<WorkNoteResponse>> GetByReportAsync(int reportId, CancellationToken ct);
}
