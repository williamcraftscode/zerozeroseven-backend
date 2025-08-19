namespace Backend.DTOs
{
    public class SignUpDTO
    {
        public required string Email { get; set; }

        public required string Password { get; set; }

        public required string ConfirmPassword { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? AgentCode { get; set; }
    }
}