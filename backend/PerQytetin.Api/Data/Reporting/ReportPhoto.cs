namespace PerQytetin.Api.Data.Reporting;

public class ReportPhoto
{
    public int Id { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public int ReportId { get; set; }
    public Report Report { get; set; } = null!;
}
