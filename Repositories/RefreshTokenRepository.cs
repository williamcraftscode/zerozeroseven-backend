using Backend.Abstract;
using Backend.Models;
using MongoDB.Driver;

namespace Backend.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly IMongoCollection<RefreshToken> _refreshTokens;
        private readonly ILogger<RefreshTokenRepository> _logger;

        public RefreshTokenRepository(IMongoDatabase database, ILogger<RefreshTokenRepository> logger)
        {
            _refreshTokens = database.GetCollection<RefreshToken>("RefreshTokens");
            _logger = logger;
        }

        public async Task<RefreshToken> CreateAsync(RefreshToken refreshToken)
        {
            await _refreshTokens.InsertOneAsync(refreshToken);
            _logger.LogInformation("🔑 Refresh token created for user {UserId}", refreshToken.UserId);
            return refreshToken;
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await _refreshTokens
                .Find(rt => rt.Token == token)
                .FirstOrDefaultAsync();
        }

        public async Task<List<RefreshToken>> GetActiveTokensByUserIdAsync(string userId)
        {
            return await _refreshTokens
                .Find(rt => rt.UserId == userId && !rt.IsRevoked && rt.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();
        }

        public async Task UpdateAsync(RefreshToken refreshToken)
        {
            await _refreshTokens.ReplaceOneAsync(rt => rt.Id == refreshToken.Id, refreshToken);
        }

        public async Task RevokeTokenAsync(string token)
        {
            var update = Builders<RefreshToken>.Update
                .Set(rt => rt.IsRevoked, true)
                .Set(rt => rt.RevokedAt, DateTime.UtcNow);

            await _refreshTokens.UpdateOneAsync(rt => rt.Token == token, update);

            _logger.LogInformation("🔒 Refresh token revoked: {Token}", token[..8] + "...");
        }

        public async Task RevokeAllUserTokensAsync(string userId)
        {
            var update = Builders<RefreshToken>.Update
                .Set(rt => rt.IsRevoked, true)
                .Set(rt => rt.RevokedAt, DateTime.UtcNow);

            await _refreshTokens.UpdateManyAsync(rt => rt.UserId == userId && !rt.IsRevoked, update);

            _logger.LogInformation("🔒 All refresh tokens revoked for user {UserId}", userId);
        }

        public async Task DeleteExpiredTokensAsync()
        {
            var result = await _refreshTokens.DeleteManyAsync(rt => rt.ExpiresAt < DateTime.UtcNow || rt.IsRevoked);

            _logger.LogInformation("🧹 Deleted {Count} expired/revoked refresh tokens", result.DeletedCount);
        }
    }
}