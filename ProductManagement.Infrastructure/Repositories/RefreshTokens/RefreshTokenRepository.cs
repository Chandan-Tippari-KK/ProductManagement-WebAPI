
using Microsoft.EntityFrameworkCore;
using ProductManagement.Application.Interfaces.RefreshTokens;
using ProductManagement.Domain.Entities;
using ProductManagement.Infrastructure.Data;

namespace ProductManagement.Infrastructure.Repositories.RefreshTokens;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ProductManagementDbContext _context;

    public RefreshTokenRepository(ProductManagementDbContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken> CreateAsync(RefreshToken refreshToken)
    {
        await _context.RefreshTokens.AddAsync(refreshToken);

        await _context.SaveChangesAsync();

        return refreshToken;
    }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
    {
        return await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
    }

    public async Task UpdateAsync(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Update(refreshToken);

        await _context.SaveChangesAsync();
    }

    public async Task<bool> RotateAsync(
        string oldTokenHash,
        DateTime revokedAt,
        RefreshToken newRefreshToken)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // Revoke the old token only if it is still active.
            int affectedRows = await _context.RefreshTokens
                .Where(rt =>
                    rt.TokenHash == oldTokenHash &&
                    rt.RevokedAt == null &&
                    rt.ExpiresAt > revokedAt)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(rt => rt.RevokedAt, revokedAt)
                    .SetProperty(
                        rt => rt.ReplacedByTokenHash,
                        newRefreshToken.TokenHash));

            // Another request may already have rotated this token.
            if (affectedRows == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            // Insert the replacement token.
            await _context.RefreshTokens.AddAsync(newRefreshToken);

            await _context.SaveChangesAsync();

            // Commit both database changes together.
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
