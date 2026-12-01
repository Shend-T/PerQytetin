using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Data.Engagement;

public class Subscription
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public int ReportId { get; set; }
    public Report Report { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
