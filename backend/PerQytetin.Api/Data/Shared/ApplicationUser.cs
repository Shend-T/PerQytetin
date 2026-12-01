using Microsoft.AspNetCore.Identity;

namespace PerQytetin.Api.Data.Shared;

public class ApplicationUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
}
