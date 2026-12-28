using MediatR;
using ProductManagement.Application.DTOs.Authentication;
using ProductManagement.Application.Interfaces.Authentication;
using ProductManagement.Application.Interfaces.RefreshTokens;
using ProductManagement.Application.Interfaces.Users;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Constants;

namespace ProductManagement.Application.Commands.Authentication;

public class RegisterUserCommandHandler
    : IRequestHandler<RegisterUserCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public RegisterUserCommandHandler(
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
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        // Step 1: Normalize email
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        // Step 2: Check whether the email already exists
        var existingUser = await _userRepository
            .GetByEmailAsync(normalizedEmail);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "An account with this email address already exists.");
        }

        // Step 3: Create the user entity
        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Role = UserRoles.User,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        // Step 4: Save user in SQL Server
        await _userRepository.CreateAsync(user);

        // Step 5: Generate JWT access token
        var tokenResult = _tokenService.GenerateToken(user);

        // Step 6: Generate a secure refresh token
        var refreshToken = _refreshTokenService.GenerateRefreshToken();

        // Step 7: Hash the refresh token before storing it
        var refreshTokenHash =
            _refreshTokenService.HashToken(refreshToken);

        // Step 8: Calculate refresh token expiry
        var refreshTokenExpiresAt =
            _refreshTokenService.GetRefreshTokenExpiration();

        // Step 9: Save the hashed refresh token in SQL Server
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            CreatedDate = DateTime.UtcNow,
            ExpiresAt = refreshTokenExpiresAt
        };

        await _refreshTokenRepository.CreateAsync(refreshTokenEntity);

        // Step 10: Return authentication response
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
