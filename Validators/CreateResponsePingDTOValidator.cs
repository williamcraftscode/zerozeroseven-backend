
using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators
{
    public class CreateResponsePingDTOValidator : AbstractValidator<CreateResponsePingDTO>
    {
        public CreateResponsePingDTOValidator()
        {
            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90m, 90m)
                .WithMessage("Latitude must be between -90 and 90 degrees")
                .When(x => x.Latitude.HasValue);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180m, 180m)
                .WithMessage("Longitude must be between -180 and 180 degrees")
                .When(x => x.Longitude.HasValue);

            RuleFor(x => x)
                .Must(HaveCompleteCoordinates)
                .WithMessage("If coordinates are provided, both latitude and longitude must be specified")
                .When(x => x.Latitude.HasValue || x.Longitude.HasValue);
        }

        /// <summary>
        /// Validates that if coordinates are provided, both latitude and longitude are present
        /// </summary>
        private static bool HaveCompleteCoordinates(CreateResponsePingDTO dto)
        {
            // If one coordinate is provided, both must be provided
            if (dto.Latitude.HasValue || dto.Longitude.HasValue)
            {
                return dto.Latitude.HasValue && dto.Longitude.HasValue;
            }

            // If neither is provided, that's also valid (random coordinates will be generated)
            return true;
        }
    }
}