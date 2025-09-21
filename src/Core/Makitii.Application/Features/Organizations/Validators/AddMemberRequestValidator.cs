using FluentValidation;
using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.Validators
{
    public class AddMemberRequestValidator : AbstractValidator<AddMemberRequest>
    {
        public AddMemberRequestValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("User ID is required");

            RuleFor(x => x.Role)
                .IsInEnum()
                .WithMessage("Please select a valid member role")
                .NotEqual(OrganizationMemberRole.Owner)
                .WithMessage("Owner role cannot be assigned through this endpoint");
        }
    }
}