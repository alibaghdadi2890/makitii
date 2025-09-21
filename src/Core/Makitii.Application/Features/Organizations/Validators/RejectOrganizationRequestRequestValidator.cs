using FluentValidation;
using Makitii.Application.Features.Organizations.DTOs;

namespace Makitii.Application.Features.Organizations.Validators
{
    public class RejectOrganizationRequestRequestValidator : AbstractValidator<RejectOrganizationRequestRequest>
    {
        public RejectOrganizationRequestRequestValidator()
        {
            RuleFor(x => x.RejectionReason)
                .NotEmpty()
                .WithMessage("Rejection reason is required")
                .Length(5, 1000)
                .WithMessage("Rejection reason must be between 5 and 1000 characters");

            RuleFor(x => x.Comments)
                .MaximumLength(1000)
                .WithMessage("Comments cannot exceed 1000 characters");
        }
    }
}