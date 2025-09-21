using FluentValidation;
using Makitii.Application.Features.Categories.DTOs;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Categories.Validators
{
    public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
    {
        public CreateCategoryRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Category name is required.")
                .Length(1, 100)
                .WithMessage("Category name must be between 1 and 100 characters.");

            RuleFor(x => x.Slug)
                .NotEmpty()
                .WithMessage("Category slug is required.")
                .Length(1, 100)
                .WithMessage("Category slug must be between 1 and 100 characters.")
                .Matches(@"^[a-z0-9-]+$")
                .WithMessage("Category slug can only contain lowercase letters, numbers, and hyphens.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Category description cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.IconUrl)
                .Must(BeValidUrlOrEmpty)
                .WithMessage("Icon URL must be a valid URL.")
                .When(x => !string.IsNullOrEmpty(x.IconUrl));

            RuleFor(x => x.ImageUrl)
                .Must(BeValidUrlOrEmpty)
                .WithMessage("Image URL must be a valid URL.")
                .When(x => !string.IsNullOrEmpty(x.ImageUrl));

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Display order must be zero or greater.");

            RuleFor(x => x.ParentCategoryId)
                .NotEqual(Guid.Empty)
                .WithMessage("Parent category ID must be a valid GUID.")
                .When(x => x.ParentCategoryId.HasValue);

            RuleForEach(x => x.Properties)
                .SetValidator(new CategoryPropertyRequestValidator());
        }

        private static bool BeValidUrlOrEmpty(string? url)
        {
            if (string.IsNullOrEmpty(url))
                return true;

            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult) 
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}