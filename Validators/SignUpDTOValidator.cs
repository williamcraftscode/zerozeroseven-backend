using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators
{
    public class SignUpValidator : AbstractValidator<SignUpDTO>
    {
        public SignUpValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required")
                .EmailAddress()
                .WithMessage("Please provide a valid email address")
                .MaximumLength(254)
                .WithMessage("Email must not exceed 254 characters");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required")
                .MinimumLength(8)
                .WithMessage("Password must be at least 8 characters long")
                .MaximumLength(100)
                .WithMessage("Password must not exceed 100 characters")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]")
                .WithMessage("Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage("Please confirm your password")
                .Equal(x => x.Password)
                .WithMessage("Passwords do not match");

            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Full name is required")
                .MinimumLength(2)
                .WithMessage("Full name must be at least 2 characters")
                .MaximumLength(50)
                .WithMessage("Full name must not exceed 50 characters")
                .Matches(@"^[a-zA-Z\s'-]+$")
                .WithMessage("Full name can only contain letters, spaces, hyphens, and apostrophes");

            RuleFor(x => x.AgentCode)
                .MaximumLength(12)
                .WithMessage("Agent code must not exceed 12 characters")
                .Matches(@"^[A-Z0-9]+$")
                .WithMessage("Agent code can only contain uppercase letters and numbers")
                .When(x => !string.IsNullOrEmpty(x.AgentCode));
        }
    }

}