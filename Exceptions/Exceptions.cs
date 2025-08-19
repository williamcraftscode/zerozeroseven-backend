namespace Backend.Exceptions
{
    public class UserExistsException : Exception
    {
        public UserExistsException(string email) : base($"An agent with email '{email}' already exists") { }
        public UserExistsException(string message, Exception innerException) : base(message, innerException) { }
    }
    public class EmailConfirmationException : Exception
    {
        public EmailConfirmationException(string email) : base($"Email cound not be confirmed for user with email '{email}'") { }
        public EmailConfirmationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class InvalidTokenException : Exception
    {
        public InvalidTokenException() : base("The provided token is invalid or has expired") { }
    }

    // Infrastructure exceptions
    public class EmailDeliveryException : Exception
    {
        public List<string> Errors { get; }

        public EmailDeliveryException(string message) : base(message)
        {
            Errors = new List<string> { message };
        }

        public EmailDeliveryException(List<string> errors) : base($"Email delivery failed: {string.Join(", ", errors)}")
        {
            Errors = errors ?? new List<string>();
        }

        public EmailDeliveryException(string message, Exception innerException) : base(message, innerException)
        {
            Errors = new List<string> { message };
        }

        public EmailDeliveryException(List<string> errors, Exception innerException)
            : base($"Email delivery failed: {string.Join(", ", errors)}", innerException)
        {
            Errors = errors ?? new List<string>();
        }
    }

    public class JwtTokenGenerationException : Exception
    {
        public JwtTokenGenerationException(string message) : base(message) { }
        public JwtTokenGenerationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class ExternalServiceException : Exception
    {
        public ExternalServiceException(string serviceName, string message)
            : base($"{serviceName} service error: {message}") { }

        public ExternalServiceException(string serviceName, string message, Exception innerException)
            : base($"{serviceName} service error: {message}", innerException) { }
    }

    // Ping-related exceptions
    public class PingNotFoundException : Exception
    {
        public PingNotFoundException(string pingId)
            : base($"Ping with ID '{pingId}' was not found") { }
    }

    public class UnauthorizedPingAccessException : Exception
    {
        public UnauthorizedPingAccessException()
            : base("You do not have permission to access this ping") { }
    }
}