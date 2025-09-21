using FluentValidation;
using Makitii.Application.Features.Ads.DTOs;

namespace Makitii.Application.Features.Ads.Validators
{
    public class AdImageMetadataRequestValidator : AbstractValidator<AdImageMetadataRequest>
    {
        public AdImageMetadataRequestValidator()
        {
            RuleFor(x => x.TempId)
                .NotEmpty().WithMessage("Temp ID is required")
                .Must(BeValidGuid).WithMessage("Temp ID must be a valid GUID");

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0).WithMessage("Display order must be 0 or greater");

            RuleFor(x => x.AltText)
                .MaximumLength(255).WithMessage("Alt text must not exceed 255 characters")
                .When(x => !string.IsNullOrEmpty(x.AltText));
        }

        private static bool BeValidGuid(string tempId)
        {
            return Guid.TryParse(tempId, out _);
        }
    }
}