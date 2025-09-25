using LibraryWebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Utils.DatabaseCleanup;

/// <summary>
/// 
/// </summary>
/// <param name="context"></param>
public class TokenCleanupService(AppDbContext context) : ITokenCleanupService
{
    /// <summary>
    /// 
    /// </summary>
    public async Task ClearRevokedTokensAsync()
    {
        var cutoffTime = DateTime.UtcNow;
        var revokedTokens = await context.RefreshTokens
            .Where(t => t.IsRevoked || t.ExpiryDate < cutoffTime)
            .ToListAsync();

        context.RefreshTokens.RemoveRange(revokedTokens);
        await context.SaveChangesAsync();
    }
}