using FluentValidation;
using Makitii.Application.Features.AnonymousTracking.DTOs;

namespace Makitii.Application.Features.AnonymousTracking.Validators
{
    public class TrackSearchRequestValidator : AbstractValidator<TrackSearchRequest>
    {
        public TrackSearchRequestValidator()
        {
            RuleFor(x => x.SearchQuery)
                .NotEmpty()
                .WithMessage("Search query is required")
                .MaximumLength(500)
                .WithMessage("Search query cannot exceed 500 characters");

            RuleFor(x => x.SessionToken)
                .MaximumLength(255)
                .WithMessage("Session token cannot exceed 255 characters")
                .When(x => !string.IsNullOrEmpty(x.SessionToken));

            RuleFor(x => x.SearchFilters)
                .MaximumLength(2000)
                .WithMessage("Search filters cannot exceed 2000 characters")
                .When(x => !string.IsNullOrEmpty(x.SearchFilters));

            RuleFor(x => x.ResultsCount)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Results count cannot be negative");

            RuleFor(x => x.SortBy)
                .MaximumLength(100)
                .WithMessage("Sort by cannot exceed 100 characters")
                .When(x => !string.IsNullOrEmpty(x.SortBy));

            RuleFor(x => x.Location)
                .MaximumLength(255)
                .WithMessage("Location cannot exceed 255 characters")
                .When(x => !string.IsNullOrEmpty(x.Location));

            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Minimum price cannot be negative")
                .When(x => x.MinPrice.HasValue);

            RuleFor(x => x.MaxPrice)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Maximum price cannot be negative")
                .When(x => x.MaxPrice.HasValue);

            RuleFor(x => x)
                .Must(x => !x.MinPrice.HasValue || !x.MaxPrice.HasValue || x.MinPrice <= x.MaxPrice)
                .WithMessage("Minimum price cannot be greater than maximum price")
                .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue);

            RuleFor(x => x.ReferrerUrl)
                .MaximumLength(1000)
                .WithMessage("Referrer URL cannot exceed 1000 characters")
                .When(x => !string.IsNullOrEmpty(x.ReferrerUrl));

            RuleFor(x => x.PageUrl)
                .MaximumLength(1000)
                .WithMessage("Page URL cannot exceed 1000 characters")
                .When(x => !string.IsNullOrEmpty(x.PageUrl));
        }
    }

    public class BrowseCategoryRequestValidator : AbstractValidator<BrowseCategoryRequest>
    {
        public BrowseCategoryRequestValidator()
        {
            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Category ID is required");

            RuleFor(x => x.SessionToken)
                .MaximumLength(255)
                .WithMessage("Session token cannot exceed 255 characters")
                .When(x => !string.IsNullOrEmpty(x.SessionToken));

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
        }
    }

    public class ApplyFilterRequestValidator : AbstractValidator<ApplyFilterRequest>
    {
        public ApplyFilterRequestValidator()
        {
            RuleFor(x => x.FilterType)
                .NotEmpty()
                .WithMessage("Filter type is required")
                .MaximumLength(100)
                .WithMessage("Filter type cannot exceed 100 characters");

            RuleFor(x => x.FilterValue)
                .NotEmpty()
                .WithMessage("Filter value is required")
                .MaximumLength(500)
                .WithMessage("Filter value cannot exceed 500 characters");

            RuleFor(x => x.SessionToken)
                .MaximumLength(255)
                .WithMessage("Session token cannot exceed 255 characters")
                .When(x => !string.IsNullOrEmpty(x.SessionToken));

            RuleFor(x => x.SearchQuery)
                .MaximumLength(500)
                .WithMessage("Search query cannot exceed 500 characters")
                .When(x => !string.IsNullOrEmpty(x.SearchQuery));

            RuleFor(x => x.AllFilters)
                .MaximumLength(2000)
                .WithMessage("All filters cannot exceed 2000 characters")
                .When(x => !string.IsNullOrEmpty(x.AllFilters));

            RuleFor(x => x.ReferrerUrl)
                .MaximumLength(1000)
                .WithMessage("Referrer URL cannot exceed 1000 characters")
                .When(x => !string.IsNullOrEmpty(x.ReferrerUrl));

            RuleFor(x => x.PageUrl)
                .MaximumLength(1000)
                .WithMessage("Page URL cannot exceed 1000 characters")
                .When(x => !string.IsNullOrEmpty(x.PageUrl));
        }
    }
}