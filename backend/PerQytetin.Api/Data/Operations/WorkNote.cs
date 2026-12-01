using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Data.Operations;

public class WorkNote
{
    public int Id { get; set; }

    public int ReportId { get; set; }
    public Report Report { get; set; } = null!;

    public int AuthorId { get; set; }
    public ApplicationUser Author { get; set; } = null!;

    public string Body { get; set; } = string.Empty;
    public bool IsInternal { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
