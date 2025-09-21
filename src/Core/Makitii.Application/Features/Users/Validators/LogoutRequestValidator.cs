using FluentValidation;
using Makitii.Application.Features.Users.DTOs;

namespace Makitii.Application.Features.Users.Validators
{
    public class LogoutRequestValidator : AbstractValidator<LogoutRequest>
    {
        public LogoutRequestValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                .WithMessage("Refresh token is required");
        }
    }
}