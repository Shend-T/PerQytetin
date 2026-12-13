using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Operations.Services;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.DTOs.Shared;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings.Operations;

namespace PerQytetin.Api.Business.Operations;

public class OperationsFacade : IOperationsFacade
{
    private readonly IAssignmentService _assignments;
    private readonly IDepartmentService _departments;
    private readonly IWorkNoteService _workNotes;
    private readonly StatusService _statuses;
    private readonly IQueueService _queues;

    public OperationsFacade(
        IDepartmentService departments,
        IAssignmentService assignments,
        IWorkNoteService workNotes,
        StatusService statuses,
        IQueueService queues
    )
    {
        _assignments = assignments;
        _statuses = statuses;
        _departments = departments;
        _workNotes = workNotes;
        _queues = queues;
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

    public Task<IReadOnlyList<StatusChangeResponse>> GetStatusHistoryAsync(
        int reportId,
        CancellationToken ct
    ) => _statuses.GetHistoryAsync(reportId, ct);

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

    // Work Note
    public Task<WorkNoteResponse> AddWorkNoteAsync(
        int reportId,
        WorkNoteRequest request,
        int authorId,
        CancellationToken ct
    ) => _workNotes.CreateAsync(reportId, request, authorId, ct);

    public Task<IReadOnlyList<WorkNoteResponse>> GetWorkNotesAsync(
        int reportId,
        CancellationToken ct
    ) => _workNotes.GetByReportAsync(reportId, ct);

    // Queue
    public Task<PagedResponse<QueueItemResponse>> GetQueueAsync(
        ReportStatus? status,
        int? categoryId,
        int page,
        int pageSize,
        CancellationToken ct
    ) => _queues.GetQueueAsync(status, categoryId, page, pageSize, ct);
}
