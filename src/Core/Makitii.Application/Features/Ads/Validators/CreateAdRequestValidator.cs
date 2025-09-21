using FluentValidation;
using Makitii.Application.Features.Ads.DTOs;

namespace Makitii.Application.Features.Ads.Validators
{
    public class CreateAdRequestValidator : AbstractValidator<CreateAdRequest>
    {
        public CreateAdRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(500).WithMessage("Title must not exceed 500 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(5000).WithMessage("Description must not exceed 5000 characters");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0")
                .When(x => x.Price.HasValue);

            RuleFor(x => x.Currency)
                .Length(3).WithMessage("Currency must be exactly 3 characters (e.g., USD, EUR)")
                .Matches(@"^[A-Z]{3}$").WithMessage("Currency must be in uppercase ISO format (e.g., USD, EUR)")
                .When(x => !string.IsNullOrEmpty(x.Currency));

            RuleFor(x => x.ContactPhone)
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number format")
                .When(x => !string.IsNullOrEmpty(x.ContactPhone));

            RuleFor(x => x.ContactEmail)
                .EmailAddress().WithMessage("Invalid email format")
                .When(x => !string.IsNullOrEmpty(x.ContactEmail));

            RuleFor(x => x.City)
                .MaximumLength(100).WithMessage("City must not exceed 100 characters")
                .When(x => !string.IsNullOrEmpty(x.City));

            RuleFor(x => x.Country)
                .MaximumLength(100).WithMessage("Country must not exceed 100 characters")
                .When(x => !string.IsNullOrEmpty(x.Country));

            RuleFor(x => x.Location)
                .MaximumLength(255).WithMessage("Location must not exceed 255 characters")
                .When(x => !string.IsNullOrEmpty(x.Location));

            RuleFor(x => x.Latitude)
                .GreaterThanOrEqualTo(-90).WithMessage("Latitude must be between -90 and 90")
                .LessThanOrEqualTo(90).WithMessage("Latitude must be between -90 and 90")
                .When(x => x.Latitude.HasValue);

            RuleFor(x => x.Longitude)
                .GreaterThanOrEqualTo(-180).WithMessage("Longitude must be between -180 and 180")
                .LessThanOrEqualTo(180).WithMessage("Longitude must be between -180 and 180")
                .When(x => x.Longitude.HasValue);

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Category is required");

            RuleFor(x => x.ExpiresAt)
                .GreaterThan(DateTime.UtcNow).WithMessage("Expiration date must be in the future")
                .When(x => x.ExpiresAt.HasValue);

            RuleFor(x => x.Tags)
                .MaximumLength(1000).WithMessage("Tags must not exceed 1000 characters")
                .When(x => !string.IsNullOrEmpty(x.Tags));

            RuleForEach(x => x.Properties).SetValidator(new AdPropertyRequestValidator());

            RuleForEach(x => x.Images).SetValidator(new AdImageMetadataRequestValidator());

            RuleFor(x => x.Images)
                .Must(HaveAtMostOnePrimary).WithMessage("Only one image can be marked as primary")
                .Must(HaveValidDisplayOrders).WithMessage("Image display orders must be unique")
                .When(x => x.Images.Any());

           
            // Custom validation: Either contact phone or email should be provided
            RuleFor(x => x)
                .Must(x => !string.IsNullOrEmpty(x.ContactPhone) || !string.IsNullOrEmpty(x.ContactEmail))
                .WithMessage("Either contact phone or email must be provided")
                .WithName("ContactInformation")
                .When(x => !x.IsOrganizationAd());
        }

        private static bool HaveAtMostOnePrimary(List<AdImageMetadataRequest> images)
        {
            return images.Count(i => i.IsPrimary) <= 1;
        }

        private static bool HaveValidDisplayOrders(List<AdImageMetadataRequest> images)
        {
            var displayOrders = images.Select(i => i.DisplayOrder).ToList();
            return displayOrders.Count == displayOrders.Distinct().Count();
        }
    }

    public class AdPropertyRequestValidator : AbstractValidator<AdPropertyRequest>
    {
        public AdPropertyRequestValidator()
        {
            RuleFor(x => x.CategoryPropertyId)
                .NotEmpty().WithMessage("Property ID is required");

            RuleFor(x => x.Value)
                .NotNull().WithMessage("Property value cannot be null")
                .MaximumLength(1000).WithMessage("Property value must not exceed 1000 characters");
        }
    }
}