namespace PerQytetin.Api.DTOs.Shared;

public record AuthResponse(bool Succeeded, IReadOnlyList<string> Errors, UserResponse? User = null);
