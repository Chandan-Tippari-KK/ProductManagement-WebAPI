using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Interfaces.Authentication;

public interface ITokenService
{
    AuthTokenResult GenerateToken(User user);
}

public class AuthTokenResult
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
