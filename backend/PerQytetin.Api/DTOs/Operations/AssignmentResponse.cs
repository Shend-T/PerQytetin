namespace PerQytetin.Api.DTOs.Operations;

public record AssignmentResponse(
    int Id,
    int ReportId,
    int DepartmentId,
    string DepartmentName,
    int AssignedToUserId,
    string AssignedToUserName,
    DateTime AssignedAt,
    DateTime? DueAt,
    bool IsActive
);
