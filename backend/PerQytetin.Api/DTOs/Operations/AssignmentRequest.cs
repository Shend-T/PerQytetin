using System.ComponentModel.DataAnnotations;

namespace PerQytetin.Api.DTOs;

public record AssignmentRequest(
    [Required] int ReportId,
    [Required] int DepartmentId,
    [Required] int AssignedToUserId,
    [Required] DateTime? DueAt
);
