using Backend.Models;

namespace Backend.Abstract
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken> CreateAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task<List<RefreshToken>> GetActiveTokensByUserIdAsync(string userId);
        Task UpdateAsync(RefreshToken refreshToken);
        Task RevokeTokenAsync(string token);
        Task RevokeAllUserTokensAsync(string userId);
        Task DeleteExpiredTokensAsync();
    }
}