using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.Features.Auth.DTOs;

public class RegisterRequestDto
{
    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(64, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}
