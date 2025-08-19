using Backend.Results;

namespace Backend.DTOs
{
    public class AuthenticationResult
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiresAt { get; set; }
        public UserInfo User { get; set; } = new UserInfo();
        public DateTime AuthenticatedAt { get; set; } = DateTime.UtcNow;
    }

}