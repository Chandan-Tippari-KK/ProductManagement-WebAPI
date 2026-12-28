
using MediatR;
using ProductManagement.Application.DTOs.Authentication;
using ProductManagement.Application.Interfaces.Authentication;
using ProductManagement.Application.Interfaces.RefreshTokens;
using ProductManagement.Application.Interfaces.Users;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Commands.Authentication;

public class LoginUserCommandHandler
    : IRequestHandler<LoginUserCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public LoginUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IRefreshTokenService refreshTokenService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _refreshTokenService = refreshTokenService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<AuthResponseDto> Handle(
        LoginUserCommand request,
        CancellationToken cancellationToken)
    {
        // Step 1: Normalize email
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        // Step 2: Find user by email
        var user = await _userRepository.GetByEmailAsync(
            normalizedEmail);

        // Step 3: Verify credentials
        if (user == null ||
            !_passwordHasher.VerifyPassword(
                request.Password,
                user.PasswordHash))
        {
            throw new UnauthorizedAccessException(
                "Invalid email address or password.");
        }

        // Step 4: Check whether account is active
        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Your account is inactive. Please contact the administrator.");
        }

        // Step 5: Generate JWT access token
        var tokenResult = _tokenService.GenerateToken(user);

        // Step 6: Generate secure refresh token
        var refreshToken = _refreshTokenService.GenerateRefreshToken();

        // Step 7: Hash the refresh token
        var refreshTokenHash =
            _refreshTokenService.HashToken(refreshToken);

        // Step 8: Calculate refresh token expiry
        var refreshTokenExpiresAt =
            _refreshTokenService.GetRefreshTokenExpiration();

        // Step 9: Create refresh token entity
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            CreatedDate = DateTime.UtcNow,
            ExpiresAt = refreshTokenExpiresAt
        };

        // Step 10: Save refresh token hash in SQL Server
        await _refreshTokenRepository.CreateAsync(refreshTokenEntity);

        // Step 11: Return authentication response
        return new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            Token = tokenResult.Token,
            ExpiresAt = tokenResult.ExpiresAt,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshTokenExpiresAt
        };
    }
}
