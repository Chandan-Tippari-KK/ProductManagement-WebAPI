using MediatR;
using ProductManagement.Application.Interfaces.Authentication;
using ProductManagement.Application.Interfaces.RefreshTokens;

namespace ProductManagement.Application.Commands.Authentication;

public class LogoutCommandHandler
    : IRequestHandler<LogoutCommand, bool>
{
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public LogoutCommandHandler(
        IRefreshTokenService refreshTokenService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _refreshTokenService = refreshTokenService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<bool> Handle(
        LogoutCommand request,
        CancellationToken cancellationToken)
    {
        // Step 1: Hash the received refresh token
        var tokenHash = _refreshTokenService.HashToken(
            request.RefreshToken);

        // Step 2: Find the refresh token in SQL Server
        var refreshToken =
            await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);

        // Step 3: Validate token existence
        if (refreshToken == null)
        {
            throw new UnauthorizedAccessException(
                "Invalid refresh token.");
        }

        // Step 4: Check whether the token is already revoked
        if (refreshToken.RevokedAt != null)
        {
            throw new UnauthorizedAccessException(
                "Refresh token has already been revoked.");
        }

        // Step 5: Revoke the refresh token
        refreshToken.RevokedAt = DateTime.UtcNow;

        // Step 6: Save changes in SQL Server
        await _refreshTokenRepository.UpdateAsync(refreshToken);

        return true;
    }
}
