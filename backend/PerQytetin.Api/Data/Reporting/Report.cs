using PerQytetin.Api.Data.Shared; // perkohshme

namespace PerQytetin.Api.Data.Reporting;

public class Report
{
    public int Id { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Submitted;
}
