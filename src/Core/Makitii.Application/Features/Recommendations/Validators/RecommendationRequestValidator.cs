using FluentValidation;
using Makitii.Application.Features.Recommendations.DTOs;

namespace Makitii.Application.Features.Recommendations.Validators
{
    public class RecommendationRequestValidator : AbstractValidator<RecommendationRequest>
    {
        public RecommendationRequestValidator()
        {
            RuleFor(x => x.Limit)
                .GreaterThan(0)
                .LessThanOrEqualTo(100)
                .WithMessage("Limit must be between 1 and 100");

            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("Invalid recommendation type");

            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinPrice.HasValue)
                .WithMessage("Minimum price must be non-negative");

            RuleFor(x => x.MaxPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxPrice.HasValue)
                .WithMessage("Maximum price must be non-negative");

            RuleFor(x => x.MaxPrice)
                .GreaterThanOrEqualTo(x => x.MinPrice)
                .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue)
                .WithMessage("Maximum price must be greater than or equal to minimum price");

            RuleFor(x => x.ExcludeAdIds)
                .Must(ids => ids == null || ids.Count <= 1000)
                .WithMessage("Cannot exclude more than 1000 ads");

            RuleFor(x => x.SessionToken)
                .Length(10, 255)
                .When(x => !string.IsNullOrEmpty(x.SessionToken))
                .WithMessage("Session token must be between 10 and 255 characters");

            RuleFor(x => x.Location)
                .Length(2, 100)
                .When(x => !string.IsNullOrEmpty(x.Location))
                .WithMessage("Location must be between 2 and 100 characters");
        }
    }
}