using FluentValidation;
using Makitii.Application.Features.Users.DTOs;

namespace Makitii.Application.Features.Users.Validators
{
    public class LoginWithPhoneRequestValidator : AbstractValidator<LoginWithPhoneRequest>
    {
        public LoginWithPhoneRequestValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\+?[1-9]\d{6,14}$").WithMessage("Invalid phone number format");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required");
        }
    }
}