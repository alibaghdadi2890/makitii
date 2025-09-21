using FluentValidation;
using Makitii.Application.Features.Categories.DTOs;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Categories.Validators
{
    public class CategoryPropertyRequestValidator : AbstractValidator<CategoryPropertyRequest>
    {
        public CategoryPropertyRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Property name is required.")
                .Length(1, 100)
                .WithMessage("Property name must be between 1 and 100 characters.")
                .Matches(@"^[a-zA-Z0-9_]+$")
                .WithMessage("Property name can only contain letters, numbers, and underscores.");

            RuleFor(x => x.DisplayName)
                .NotEmpty()
                .WithMessage("Property display name is required.")
                .Length(1, 100)
                .WithMessage("Property display name must be between 1 and 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Property description cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.PropertyType)
                .IsInEnum()
                .WithMessage("Property type must be a valid type.");

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Display order must be zero or greater.");

            RuleFor(x => x.Options)
                .NotEmpty()
                .WithMessage("Options are required for dropdown, multi-select, radio, and checkbox property types.")
                .When(x => RequiresOptions(x.PropertyType));

            RuleFor(x => x.MinValue)
                .LessThanOrEqualTo(x => x.MaxValue)
                .WithMessage("Minimum value must be less than or equal to maximum value.")
                .When(x => x.MinValue.HasValue && x.MaxValue.HasValue);

            RuleFor(x => x.MinLength)
                .LessThanOrEqualTo(x => x.MaxLength)
                .WithMessage("Minimum length must be less than or equal to maximum length.")
                .When(x => x.MinLength.HasValue && x.MaxLength.HasValue);

            RuleFor(x => x.MinLength)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Minimum length must be zero or greater.")
                .When(x => x.MinLength.HasValue);

            RuleFor(x => x.MaxLength)
                .GreaterThan(0)
                .WithMessage("Maximum length must be greater than zero.")
                .When(x => x.MaxLength.HasValue);

            RuleFor(x => x.Placeholder)
                .MaximumLength(255)
                .WithMessage("Placeholder cannot exceed 255 characters.")
                .When(x => !string.IsNullOrEmpty(x.Placeholder));

            RuleFor(x => x.HelpText)
                .MaximumLength(500)
                .WithMessage("Help text cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.HelpText));

            RuleFor(x => x.ValidationRules)
                .MaximumLength(2000)
                .WithMessage("Validation rules cannot exceed 2000 characters.")
                .When(x => !string.IsNullOrEmpty(x.ValidationRules));

            RuleFor(x => x.DefaultValue)
                .MaximumLength(1000)
                .WithMessage("Default value cannot exceed 1000 characters.")
                .When(x => !string.IsNullOrEmpty(x.DefaultValue));

            // Custom validation for property type-specific constraints
            RuleFor(x => x)
                .Must(BeValidPropertyConfiguration)
                .WithMessage("Property configuration is invalid for the specified type.");
        }

        private static bool RequiresOptions(CategoryPropertyType propertyType)
        {
            return propertyType is CategoryPropertyType.Dropdown 
                                or CategoryPropertyType.MultiSelect 
                                or CategoryPropertyType.Radio 
                                or CategoryPropertyType.Checkbox;
        }

        private static bool BeValidPropertyConfiguration(CategoryPropertyRequest property)
        {
            // For dropdown/select types, ensure options are provided
            if (RequiresOptions(property.PropertyType))
            {
                return property.Options.Count > 0;
            }

            // For numeric types, validate ranges make sense
            if (property.PropertyType is CategoryPropertyType.Number 
                                      or CategoryPropertyType.Currency 
                                      or CategoryPropertyType.Range)
            {
                if (property.MinValue.HasValue && property.MaxValue.HasValue)
                {
                    return property.MinValue <= property.MaxValue;
                }
            }

            // For text types, validate length constraints
            if (property.PropertyType is CategoryPropertyType.Text 
                                      or CategoryPropertyType.Email 
                                      or CategoryPropertyType.Phone 
                                      or CategoryPropertyType.Url)
            {
                if (property.MinLength.HasValue && property.MaxLength.HasValue)
                {
                    return property.MinLength <= property.MaxLength;
                }
            }

            return true;
        }
    }
}