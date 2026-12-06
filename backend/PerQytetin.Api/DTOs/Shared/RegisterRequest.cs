using System.ComponentModel.DataAnnotations;

namespace PerQytetin.Api.DTOs.Shared;

public record RegisterRequest(
    [Required] string FullName,
    [Required, EmailAddress] string Email,
    [Required] string Password
);
