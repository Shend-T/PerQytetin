using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.DTOs.Operations;

namespace PerQytetin.Api.Mappings.Operations;

public static class DepartmentMappings
{
    public static DepartmentResponse ToDepartmentResponse(this Department department) =>
        new(department.Id, department.Name, department.Municipality, department.ContactEmail);
}
