using FluentValidation;
using Makitii.Application.Features.Organizations.DTOs;

namespace Makitii.Application.Features.Organizations.Validators
{
    public class ApproveOrganizationRequestRequestValidator : AbstractValidator<ApproveOrganizationRequestRequest>
    {
        public ApproveOrganizationRequestRequestValidator()
        {
            RuleFor(x => x.Comments)
                .MaximumLength(1000)
                .WithMessage("Comments cannot exceed 1000 characters");

            RuleFor(x => x.Website)
                .Must(BeValidUrl)
                .When(x => !string.IsNullOrEmpty(x.Website))
                .WithMessage("Please enter a valid website URL");

            RuleFor(x => x.ContactEmail)
                .EmailAddress()
                .When(x => !string.IsNullOrEmpty(x.ContactEmail))
                .WithMessage("Please enter a valid email address");

            RuleFor(x => x.Address)
                .MaximumLength(500)
                .WithMessage("Address cannot exceed 500 characters");

            RuleFor(x => x.City)
                .MaximumLength(100)
                .WithMessage("City cannot exceed 100 characters");

            RuleFor(x => x.Country)
                .MaximumLength(100)
                .WithMessage("Country cannot exceed 100 characters");

        }

        private bool BeValidUrl(string? url)
        {
            if (string.IsNullOrEmpty(url))
                return true;

            return Uri.TryCreate(url, UriKind.Absolute, out var result) &&
                   (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
        }
    }
}