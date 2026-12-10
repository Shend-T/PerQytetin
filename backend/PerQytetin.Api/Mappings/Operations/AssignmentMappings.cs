using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.DTOs.Operations;

namespace PerQytetin.Api.Mappings.Operations;

public static class AssignmentMappings
{
    public static AssignmentResponse ToAssignmentResponse(this Assignment assignment) =>
        new(
            assignment.Id,
            assignment.ReportId,
            assignment.DepartmentId,
            assignment.Department.Name,
            assignment.AssignedToUserId,
            assignment.AssignedToUser.FullName,
            assignment.AssignedAt,
            assignment.DueAt,
            assignment.IsActive
        );
}
