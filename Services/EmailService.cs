using Backend.Abstract;
using Backend.Exceptions;
using Mailjet.Client;
using Mailjet.Client.Resources;

namespace Backend.Services
{
    public class EmailService : IEmailService
    {
        private readonly IMailjetClient _mailjetClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IMailjetClient mailjetClient, IConfiguration configuration, ILogger<EmailService> logger)
        {
            _mailjetClient = mailjetClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailConfirmationAsync(string email, string fullName, string confirmationLink)
        {
            var apiKey = _configuration["Mailjet:ApiKey"];
            var secretKey = _configuration["Mailjet:ApiSecret"];
            var fromEmail = _configuration["Mailjet:FromEmail"];
            var fromName = _configuration["Mailjet:FromName"];

            _logger.LogInformation("Sending email confirmation to {Email}...", email);

            MailjetClient client = new MailjetClient(apiKey, secretKey);
            MailjetRequest request = new MailjetRequest
            {
                Resource = Send.Resource,
            }
            .Property(Send.FromEmail, fromEmail)
            .Property(Send.FromName, fromName)
            .Property(Send.Subject, "Confirm Your MI6 Agent Registration")
            .Property(Send.TextPart, GenerateConfirmationEmailText(fullName, confirmationLink))
            .Property(Send.HtmlPart, GenerateConfirmationEmailHtml(fullName, confirmationLink))
            .Property(Send.To, $"{fullName} <{email}>");

            MailjetResponse response = await client.PostAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Confirmation email delivery failed for {Email}. Status: {StatusCode}", email, response.StatusCode);
                throw new EmailDeliveryException($"Email delivery failed: Status Code: {response.StatusCode}");
            }

            _logger.LogInformation("Email confirmation sent successfully to {Email}. MessageID: {MessageID}", email, response.GetData()?[0]?["MessageID"]);
        }

        public async Task SendWelcomeEmailAsync(string email, string fullName, string agentCode)
        {
            var apiKey = _configuration["Mailjet:ApiKey"];
            var secretKey = _configuration["Mailjet:ApiSecret"];
            var fromEmail = _configuration["Mailjet:FromEmail"];
            var fromName = _configuration["Mailjet:FromName"];

            _logger.LogInformation("Sending welcome email to {Email}...", email);

            MailjetClient client = new MailjetClient(apiKey, secretKey);
            MailjetRequest request = new MailjetRequest
            {
                Resource = Send.Resource,
            }
            .Property(Send.FromEmail, fromEmail)
            .Property(Send.FromName, fromName)
            .Property(Send.Subject, $"🎯 Welcome to MI6, Agent {agentCode}")
            .Property(Send.TextPart, GenerateWelcomeEmailText(fullName, agentCode))
            .Property(Send.HtmlPart, GenerateWelcomeEmailHtml(fullName, agentCode))
            .Property(Send.To, $"{fullName} <{email}>");

            MailjetResponse response = await client.PostAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Welcome email delivery failed for {Email}. Status: {StatusCode}", email, response.StatusCode);
                throw new EmailDeliveryException($"Welcome email delivery failed: Status Code: {response.StatusCode}");
            }

            _logger.LogInformation("Welcome email sent successfully to {Email}. MessageID: {MessageID}", email, response.GetData()?[0]?["MessageID"]);
        }


        private string GenerateConfirmationEmailHtml(string fullName, string confirmationLink)
        {
            return $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='utf-8'>
                    <title>Confirm Your MI6 Agent Registration</title>
                </head>
                <body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <div style='background-color: #1a1a1a; color: #ffffff; padding: 20px; text-align: center;'>
                        <h1>🔐 MI6 Agent Registration</h1>
                    </div>
                    <div style='padding: 20px; background-color: #f9f9f9; text-align: center;'>
                        <h2>Welcome, Agent {fullName}!</h2>
                        <p>Your MI6 agent registration is almost complete. </p>
                        <p>Please click the button below to confirm your email address</p>
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{confirmationLink}' style='background-color: #007bff; color: white; padding: 15px 30px; text-decoration: none; border-radius: 5px; display: inline-block;'>
                                Confirm Email Address
                            </a>
                        </div>
                        <p>If the button doesn't work, copy and paste this link into your browser:</p>
                        <p style='word-break: break-all; background-color: #e9ecef; padding: 10px; border-radius: 3px;'>{confirmationLink}</p>
                        <p style='color: #666; font-size: 12px; margin-top: 30px;'>
                            This email was sent from the MI6 Registration System. If you didn't request this, please ignore this email.
                        </p>
                    </div>
                </body>
                </html>";
        }

        private string GenerateConfirmationEmailText(string fullName, string confirmationLink)
        {
            return $@"Welcome, Agent {fullName}!
                    Your MI6 agent registration is almost complete. Please visit the following link to confirm your email address:
                    {confirmationLink}
                    If you didn't request this registration, please ignore this email.
                    - MI6 Registration System";
        }
        private string GenerateWelcomeEmailHtml(string fullName, string agentCode)
        {
            return $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <style>
                            body {{ font-family: 'Arial', sans-serif; margin: 0; padding: 0; }}
                            .container {{ max-width: 600px; margin: 0 auto; border-radius: 10px; overflow: hidden; }}
                            .header {{ background: linear-gradient(135deg, #00b894 0%, #00a085 100%); padding: 30px; text-align: center; }}
                            .content {{ padding: 30px; text-align: center;}}
                            .agent-card {{ border: 2px solid #00b894; border-radius: 10px; padding: 20px; margin: 20px 0; text-align: center; }}
                            .footer {{ background-color: #1a1a1a; padding: 20px; text-align: center; font-size: 12px; color: #888; }}
                        </style>
                    </head>
                    <body>
                        <div class='container'>
                            <div class='header'>
                                <h1>🎯 MISSION ACTIVATED</h1>
                                <p>Welcome to Her Majesty's Secret Intelligence Service</p>
                            </div>
                            <div class='content'>
                                <h2>Congratulations, Agent {agentCode}</h2>
                                
                                <div class='agent-card'>
                                    <h3>🆔 AGENT CREDENTIALS CONFIRMED</h3>
                                    <p><strong>Agent Name:</strong> {fullName}</p>
                                    <p><strong>Agent Code:</strong> {agentCode}</p>
                                    <p><strong>Security Status:</strong> ACTIVE</p>
                                    <p><strong>Clearance Level:</strong> CLASSIFIED</p>
                                </div>
                                
                                <p>Your registration has been successfully confirmed. You now have access to:</p>
                                <ul>
                                    <li>🔐 Secure communication channels</li>
                                    <li>📍 Location ping system</li>
                                    <li>📊 Mission briefings and updates</li>
                                    <li>🤝 Handler communication network</li>
                                </ul>
                                
                                
                                <hr style='border: 1px solid #444; margin: 30px 0;'>
                                
                                <p style='text-align: center;'> > <em>""The Double-O prefix indicates that an agent has a license to kill.""</em> < </p>
                                <p style='text-align: right;'>- M</p>
                            </div>
                            <div class='footer'>
                                <p>MI6 - Secret Intelligence Service | Vauxhall Cross, London</p>
                                <p>This communication is classified. Unauthorized disclosure is prohibited.</p>
                            </div>
                        </div>
                    </body>
                    </html>";
        }

        private string GenerateWelcomeEmailText(string fullName, string agentCode)
        {
            return $@"
                    MISSION ACTIVATED - Welcome to Her Majesty's Secret Intelligence Service

                    Congratulations, Agent {agentCode}

                    AGENT CREDENTIALS CONFIRMED
                    Agent Name: {fullName}
                    Agent Code: {agentCode}
                    Security Status: ACTIVE
                    Clearance Level: CLASSIFIED

                    Your registration has been successfully confirmed. You now have access to:
                    - Secure communication channels
                    - Location ping system  

                    MI6 - Secret Intelligence Service
                    Vauxhall Cross, London
                    This communication is classified. Unauthorized disclosure is prohibited.
                    ";
        }
    }
}