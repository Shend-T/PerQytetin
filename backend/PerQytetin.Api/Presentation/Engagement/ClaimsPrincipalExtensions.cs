using System.Security.Claims;

namespace PerQytetin.Api.Presentation.Engagement;

internal static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Id-ja e përdoruesit të kyçur (ClaimTypes.NameIdentifier), ose null.
    /// </summary>
    public static int? GetUserId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;
}
