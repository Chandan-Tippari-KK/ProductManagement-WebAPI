using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Interfaces.RefreshTokens;

public interface IRefreshTokenRepository
{
    Task<RefreshToken> CreateAsync(RefreshToken refreshToken);

    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);

    Task UpdateAsync(RefreshToken refreshToken);

    Task<bool> RotateAsync(
        string oldTokenHash,
        DateTime revokedAt,
        RefreshToken newRefreshToken);
}

