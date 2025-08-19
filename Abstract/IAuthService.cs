using Backend.DTOs;
using Backend.Results;

namespace Backend.Abstract
{
    public interface IAuthService
    {
        Task<Result<SignUpResult>> SignUpAsync(SignUpDTO dto);
        Task<Result<LogoutResult>> LogoutAsync(string userId);
        Task<Result<AuthenticationResult>> ConfirmEmailAsync(string userId, string token);
        Task<Result<AuthenticationResult>> LoginAsync(LoginDTO dto);
        Task<Result<TokenRefreshResult>> RefreshTokenAsync(RefreshTokenDTO dto);
    }
}