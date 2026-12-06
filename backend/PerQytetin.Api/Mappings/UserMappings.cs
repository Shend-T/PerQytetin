using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Shared;

namespace PerQytetin.Api.Mappings;

public static class UserMappings
{
    public static UserResponse ToUserResponse(
        this ApplicationUser user,
        IEnumerable<string> roles
    ) => new(user.Id, user.Email ?? string.Empty, user.FullName, roles.ToList());
}
