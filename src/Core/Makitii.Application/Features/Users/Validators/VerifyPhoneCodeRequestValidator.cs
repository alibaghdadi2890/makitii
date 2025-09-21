using FluentValidation;
using Makitii.Application.Features.Users.DTOs;

namespace Makitii.Application.Features.Users.Validators
{
    public class VerifyPhoneCodeRequestValidator : AbstractValidator<VerifyPhoneCodeRequest>
    {
        public VerifyPhoneCodeRequestValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\+?[1-9]\d{6,14}$").WithMessage("Invalid phone number format");

            RuleFor(x => x.VerificationCode)
                .NotEmpty().WithMessage("Verification code is required")
                .Matches(@"^\d{6}$").WithMessage("Verification code must be 6 digits");
        }
    }
}