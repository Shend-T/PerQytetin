using System.ComponentModel.DataAnnotations;

namespace PerQytetin.Api.DTOs.Operations;

public record CreateDepartmentRequest(
    [Required] string Name,
    [Required] string Municipality,
    [Required] string ContactEmail
);
