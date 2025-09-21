using FluentValidation;
using Makitii.Application.Features.Users.DTOs;

namespace Makitii.Application.Features.Users.Validators
{
    public class UpdateUserStatusRequestValidator : AbstractValidator<UpdateUserStatusRequest>
    {
        public UpdateUserStatusRequestValidator()
        {
            RuleFor(x => x.DeactivationReason)
                .NotEmpty()
                .When(x => !x.IsActive)
                .WithMessage("Deactivation reason is required when deactivating a user")
                .MaximumLength(500)
                .WithMessage("Deactivation reason cannot exceed 500 characters");
        }
    }
}