namespace Backend.DTOs
{
    public class TokenRefreshResult
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime RefreshedAt { get; set; } = DateTime.UtcNow;
    }
}