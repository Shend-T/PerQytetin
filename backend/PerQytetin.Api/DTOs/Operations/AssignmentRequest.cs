using System.ComponentModel.DataAnnotations;

namespace PerQytetin.Api.DTOs.Operations;

public record AssignmentRequest(
    [Required] int ReportId,
    [Required] int DepartmentId,
    [Required] int AssignedToUserId,
    DateTime? DueAt
);
