namespace PerQytetin.Api.DTOs.Shared;

public record UserResponse(int Id, string Email, string FullName, IReadOnlyList<string> Roles);
