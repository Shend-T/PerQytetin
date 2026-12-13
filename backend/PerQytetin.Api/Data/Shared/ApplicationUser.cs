using Microsoft.AspNetCore.Identity;
using PerQytetin.Api.Data.Engagement;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.Data.Reporting;

namespace PerQytetin.Api.Data.Shared;

public class ApplicationUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;

    public ICollection<Report> Reports { get; set; } = new List<Report>();

    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
}
