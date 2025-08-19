namespace Backend.Abstract
{
    public interface IEmailService
    {
        Task SendEmailConfirmationAsync(string email, string fullName, string confirmationLink);
        Task SendWelcomeEmailAsync(string email, string fullName, string agentCode);
    }

}