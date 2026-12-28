namespace ProductManagement.Application.Interfaces.Authentication;

public interface IRefreshTokenService
{
    // Generates a cryptographically secure random refresh token.
    string GenerateRefreshToken();

    // Converts the original refresh token into a SHA-256 hash.
    string HashToken(string token);

    // Calculates the refresh token expiration date.
    DateTime GetRefreshTokenExpiration();
}
