using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Data.Operations;

public class Assignment
{
    public int Id { get; set; }

    public int ReportId { get; set; }
    public Report Report { get; set; } = null!;

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public int AssignedToUserId { get; set; }
    public ApplicationUser AssignedToUser { get; set; } = null!;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueAt { get; set; }
    public bool IsActive { get; set; } = true;
}
