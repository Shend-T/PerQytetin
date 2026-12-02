using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Data.Operations;

public class StatusChange
{
    public int Id { get; set; }

    public int ReportId { get; set; }
    public Report Report { get; set; } = null!;

    public int ChangedByUserId { get; set; }
    public ApplicationUser ChangedByUser { get; set; } = null!;

    public ReportStatus? FromStatus { get; set; } = null;
    public ReportStatus ToStatus { get; set; }
    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
