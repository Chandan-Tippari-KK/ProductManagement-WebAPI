using Microsoft.Extensions.Options;
using ProductManagement.Application.Interfaces.Authentication;
using ProductManagement.Infrastructure.Configuration;
using System.Security.Cryptography;

namespace ProductManagement.Infrastructure.Services.Authentication;
public class RefreshTokenService : IRefreshTokenService
{
    private readonly JwtSettings _jwtSettings;

    public RefreshTokenService(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }

    public string GenerateRefreshToken()
    {
        byte[] randomBytes = new byte[64];

        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }

        return Convert.ToBase64String(randomBytes);
    }

    public string HashToken(string token)
    {
        byte[] tokenBytes = System.Text.Encoding.UTF8.GetBytes(token);

        byte[] hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToBase64String(hashBytes);
    }

    public DateTime GetRefreshTokenExpiration()
    {
        return DateTime.UtcNow.AddDays(
            _jwtSettings.RefreshTokenExpirationInDays);
    }
}
