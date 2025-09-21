using FluentValidation;
using Makitii.Application.Features.Users.DTOs;

namespace Makitii.Application.Features.Users.Validators
{
    public class PhoneVerificationRequestValidator : AbstractValidator<PhoneVerificationRequest>
    {
        public PhoneVerificationRequestValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\+?[1-9]\d{6,14}$").WithMessage("Invalid phone number format. Please include country code (e.g., +1234567890)");
        }
    }
}