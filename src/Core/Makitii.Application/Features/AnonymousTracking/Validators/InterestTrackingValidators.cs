using FluentValidation;
using Makitii.Application.Features.AnonymousTracking.DTOs;

namespace Makitii.Application.Features.AnonymousTracking.Validators
{
    public class UpdateInterestRequestValidator : AbstractValidator<UpdateInterestRequest>
    {
        public UpdateInterestRequestValidator()
        {
            RuleFor(x => x.SessionToken)
                .NotEmpty()
                .WithMessage("Session token is required")
                .MaximumLength(255)
                .WithMessage("Session token cannot exceed 255 characters");

            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Category ID is required");

            RuleFor(x => x.ScoreIncrement)
                .GreaterThan(0)
                .WithMessage("Score increment must be greater than 0")
                .LessThanOrEqualTo(100)
                .WithMessage("Score increment cannot exceed 100 points");
        }
    }

    public class CreateAnonymousSessionRequestValidator : AbstractValidator<CreateAnonymousSessionRequest>
    {
        public CreateAnonymousSessionRequestValidator()
        {
            RuleFor(x => x.IpAddress)
                .MaximumLength(45)
                .WithMessage("IP address cannot exceed 45 characters")
                .When(x => !string.IsNullOrEmpty(x.IpAddress));

            RuleFor(x => x.UserAgent)
                .MaximumLength(2000)
                .WithMessage("User agent cannot exceed 2000 characters")
                .When(x => !string.IsNullOrEmpty(x.UserAgent));

            RuleFor(x => x.Country)
                .MaximumLength(100)
                .WithMessage("Country cannot exceed 100 characters")
                .When(x => !string.IsNullOrEmpty(x.Country));

            RuleFor(x => x.City)
                .MaximumLength(100)
                .WithMessage("City cannot exceed 100 characters")
                .When(x => !string.IsNullOrEmpty(x.City));

            RuleFor(x => x.Region)
                .MaximumLength(100)
                .WithMessage("Region cannot exceed 100 characters")
                .When(x => !string.IsNullOrEmpty(x.Region));

            RuleFor(x => x.ExpiryHours)
                .GreaterThan(0)
                .WithMessage("Expiry hours must be greater than 0")
                .LessThanOrEqualTo(8760) // 1 year
                .WithMessage("Expiry hours cannot exceed 1 year (8760 hours)")
                .When(x => x.ExpiryHours.HasValue);
        }
    }

    public class TrackActivityRequestValidator : AbstractValidator<TrackActivityRequest>
    {
        public TrackActivityRequestValidator()
        {
            RuleFor(x => x.SessionToken)
                .NotEmpty()
                .WithMessage("Session token is required")
                .MaximumLength(255)
                .WithMessage("Session token cannot exceed 255 characters");

            RuleFor(x => x.ActivityType)
                .IsInEnum()
                .WithMessage("Invalid activity type");

            RuleFor(x => x.SearchQuery)
                .MaximumLength(500)
                .WithMessage("Search query cannot exceed 500 characters")
                .When(x => !string.IsNullOrEmpty(x.SearchQuery));

            RuleFor(x => x.SearchFilters)
                .MaximumLength(2000)
                .WithMessage("Search filters cannot exceed 2000 characters")
                .When(x => !string.IsNullOrEmpty(x.SearchFilters));

            RuleFor(x => x.DwellTimeSeconds)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Dwell time cannot be negative")
                .When(x => x.DwellTimeSeconds.HasValue);

            RuleFor(x => x.ReferrerUrl)
                .MaximumLength(1000)
                .WithMessage("Referrer URL cannot exceed 1000 characters")
                .When(x => !string.IsNullOrEmpty(x.ReferrerUrl));

            RuleFor(x => x.PageUrl)
                .MaximumLength(1000)
                .WithMessage("Page URL cannot exceed 1000 characters")
                .When(x => !string.IsNullOrEmpty(x.PageUrl));

            RuleFor(x => x.AdditionalData)
                .MaximumLength(5000)
                .WithMessage("Additional data cannot exceed 5000 characters")
                .When(x => !string.IsNullOrEmpty(x.AdditionalData));
        }
    }
}