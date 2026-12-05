using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Data.Reporting;

public class Report
{
    public int Id { get; set; }
    public string ReferenceCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Submitted;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CitizenId { get; set; }
    public ApplicationUser Citizen { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ReportPhoto? Photo { get; set; }
}
