using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators
{
    public class RefreshTokenDTOValidator : AbstractValidator<RefreshTokenDTO>
    {
        public RefreshTokenDTOValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                .WithMessage("Refresh token is required")
                .MinimumLength(10)
                .WithMessage("Invalid refresh token format")
                .MaximumLength(500)
                .WithMessage("Refresh token is too long")
                .Must(BeValidBase64String)
                .WithMessage("Refresh token must be a valid base64 encoded string");
        }

        /// <summary>
        /// Validates that the refresh token is a valid base64 string
        /// </summary>
        private static bool BeValidBase64String(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return false;

            try
            {
                // Try to decode the base64 string
                Convert.FromBase64String(token);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}