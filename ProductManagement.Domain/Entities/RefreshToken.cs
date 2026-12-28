namespace ProductManagement.Domain.Entities;

public class RefreshToken
{
    public int Id { get; set; }

    public int UserId { get; set; }

    // Stores the hashed refresh token, never the original token.
    public string TokenHash { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresAt { get; set; }

    // Null means the token has not been revoked.
    public DateTime? RevokedAt { get; set; }

    // Stores the hash of the replacement token after rotation.
    public string? ReplacedByTokenHash { get; set; }
}
