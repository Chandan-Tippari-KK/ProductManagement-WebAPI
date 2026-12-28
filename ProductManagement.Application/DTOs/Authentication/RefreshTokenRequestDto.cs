using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs.Authentication;

public class RefreshTokenRequestDto
{
    [Required(ErrorMessage = "Refresh token is required.")]
    public string RefreshToken { get; set; } = string.Empty;
}
