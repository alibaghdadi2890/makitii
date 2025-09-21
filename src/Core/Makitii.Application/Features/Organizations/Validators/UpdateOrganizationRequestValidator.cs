using FluentValidation;
using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.Validators
{
    public class UpdateOrganizationRequestValidator : AbstractValidator<UpdateOrganizationRequest>
    {
        public UpdateOrganizationRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Organization name is required")
                .Length(2, 255)
                .WithMessage("Organization name must be between 2 and 255 characters")
                .Matches(@"^[a-zA-Z0-9\s\-\.\&]+$")
                .WithMessage("Organization name can only contain letters, numbers, spaces, hyphens, periods, and ampersands");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description is required")
                .Length(10, 2000)
                .WithMessage("Description must be between 10 and 2000 characters");

            RuleFor(x => x.ContactPhone)
                .NotEmpty()
                .WithMessage("Contact phone is required")
                .Matches(@"^\+?[1-9]\d{1,14}$")
                .WithMessage("Please enter a valid phone number");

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


            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage("Please select a valid organization status");

            RuleFor(x => x.SuspensionReason)
                .NotEmpty()
                .When(x => x.Status == OrganizationStatus.Suspended)
                .WithMessage("Suspension reason is required when suspending an organization")
                .MaximumLength(1000)
                .WithMessage("Suspension reason cannot exceed 1000 characters");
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