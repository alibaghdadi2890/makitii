using FluentValidation;
using Makitii.Application.Features.Ads.DTOs;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Ads.Validators
{
    public class UpdateAdStatusRequestValidator : AbstractValidator<UpdateAdStatusRequest>
    {
        public UpdateAdStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Invalid ad status");

            RuleFor(x => x.RejectionReason)
                .NotEmpty()
                .When(x => x.Status == AdStatus.Rejected)
                .WithMessage("Rejection reason is required when rejecting an ad")
                .MaximumLength(500)
                .WithMessage("Rejection reason cannot exceed 500 characters");

            RuleFor(x => x.ModerationNotes)
                .MaximumLength(1000)
                .WithMessage("Moderation notes cannot exceed 1000 characters");
        }
    }
}