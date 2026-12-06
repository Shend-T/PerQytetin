using System.ComponentModel.DataAnnotations;

namespace PerQytetin.Api.DTOs.Shared;

public record LoginRequest([Required] string Email, [Required] string Password);
