using MediatR;
using ProductManagement.Application.DTOs.Authentication;
using ProductManagement.Application.Interfaces.Authentication;
using ProductManagement.Application.Interfaces.RefreshTokens;
using ProductManagement.Application.Interfaces.Users;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Commands.Authentication;

public class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public RefreshTokenCommandHandler(
        IUserRepository userRepository,
        ITokenService tokenService,
        IRefreshTokenService refreshTokenService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _refreshTokenService = refreshTokenService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<AuthResponseDto> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        // Step 1: Hash the received refresh token.
        var tokenHash = _refreshTokenService.HashToken(
            request.RefreshToken);

        // Step 2: Find the refresh token in SQL Server.
        var existingRefreshToken =
            await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);

        // Step 3: Validate token existence.
        if (existingRefreshToken == null)
        {
            throw new UnauthorizedAccessException(
                "Invalid refresh token.");
        }

        // Step 4: Validate token revocation.
        if (existingRefreshToken.RevokedAt != null)
        {
            throw new UnauthorizedAccessException(
                "Refresh token has already been revoked.");
        }

        // Step 5: Validate token expiration.
        if (existingRefreshToken.ExpiresAt <= DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException(
                "Refresh token has expired. Please log in again.");
        }

        // Step 6: Retrieve the associated user.
        var user = await _userRepository.GetByIdAsync(
            existingRefreshToken.UserId);

        // Step 7: Validate user existence and account status.
        if (user == null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "User account is unavailable.");
        }

        // Step 8: Generate a new JWT access token.
        var tokenResult = _tokenService.GenerateToken(user);

        // Step 9: Generate a new refresh token.
        var newRefreshToken =
            _refreshTokenService.GenerateRefreshToken();

        // Step 10: Hash the new refresh token.
        var newRefreshTokenHash =
            _refreshTokenService.HashToken(newRefreshToken);

        // Step 11: Calculate the new refresh token expiry.
        var now = DateTime.UtcNow;

        var newRefreshTokenExpiresAt =
            _refreshTokenService.GetRefreshTokenExpiration();

        // Step 12: Create the replacement refresh-token entity.
        var newRefreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefreshTokenHash,
            CreatedDate = now,
            ExpiresAt = newRefreshTokenExpiresAt
        };

        // Step 13: Atomically revoke the old token
        // and save the replacement token.
        bool rotationSucceeded =
            await _refreshTokenRepository.RotateAsync(
                tokenHash,
                now,
                newRefreshTokenEntity);

        // Step 14: Reject concurrent or unsuccessful rotation.
        if (!rotationSucceeded)
        {
            throw new UnauthorizedAccessException(
                "Refresh token has already been used, revoked, or expired.");
        }

        // Step 15: Return the new authentication response.
        return new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            Token = tokenResult.Token,
            ExpiresAt = tokenResult.ExpiresAt,
            RefreshToken = newRefreshToken,
            RefreshTokenExpiresAt = newRefreshTokenExpiresAt
        };
    }
}