using Backend.Entities;
using Backend.Models;

namespace Backend.Abstract
{
    public interface IJwtService
    {
        Task<string> GenerateJwtTokenAsync(ApplicationUser user);
        Task<RefreshToken> GenerateRefreshTokenAsync(ApplicationUser user);
        Task<(string accessToken, RefreshToken refreshToken)> RefreshTokenAsync(string refreshToken);
    }
}