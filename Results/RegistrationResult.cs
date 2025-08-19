namespace Backend.DTOs
{
    public class SignUpResult
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? AgentCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool RequiresEmailConfirmation { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}