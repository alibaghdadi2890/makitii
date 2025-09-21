using Makitii.Application.Features.Categories.DTOs;
using Makitii.Domain.Entities;

namespace Makitii.Application.Features.Categories.Mapping
{
    public static class CategoryPropertyMapper
    {
        public static CategoryPropertyDto ToDto(this CategoryProperty property)
        {
            return new CategoryPropertyDto
            {
                Id = property.Id,
                CategoryId = property.CategoryId,
                Name = property.Name,
                DisplayName = property.DisplayName,
                Description = property.Description,
                PropertyType = property.PropertyType,
                PropertyTypeName = property.PropertyType.ToString(),
                IsRequired = property.IsRequired,
                IsSearchable = property.IsSearchable,
                IsFilterable = property.IsFilterable,
                DisplayOrder = property.DisplayOrder,
                DefaultValue = property.DefaultValue,
                ValidationRules = property.ValidationRules,
                Options = property.GetOptionsAsList(),
                MinLength = property.MinLength,
                MaxLength = property.MaxLength,
                MinValue = property.MinValue,
                MaxValue = property.MaxValue,
                Placeholder = property.Placeholder,
                HelpText = property.HelpText,
                IsActive = property.IsActive,
                CreatedAt = property.CreatedAt,
                UpdatedAt = property.UpdatedAt
            };
        }

        public static IEnumerable<CategoryPropertyDto> ToDto(this IEnumerable<CategoryProperty> properties)
        {
            return properties.Select(p => p.ToDto());
        }
    }
}