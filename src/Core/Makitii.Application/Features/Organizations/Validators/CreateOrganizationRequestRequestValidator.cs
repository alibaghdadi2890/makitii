using FluentValidation;
using Makitii.Application.Features.Organizations.DTOs;

namespace Makitii.Application.Features.Organizations.Validators
{
    public class CreateOrganizationRequestRequestValidator : AbstractValidator<CreateOrganizationRequestRequest>
    {
        public CreateOrganizationRequestRequestValidator()
        {
            RuleFor(x => x.OrganizationName)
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

            RuleFor(x => x.Comments)
                .MaximumLength(1000)
                .WithMessage("Comments cannot exceed 1000 characters");
        }
    }
}