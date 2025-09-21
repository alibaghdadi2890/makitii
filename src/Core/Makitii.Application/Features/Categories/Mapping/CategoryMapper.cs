using Makitii.Application.Features.Categories.DTOs;
using Makitii.Domain.Entities;

namespace Makitii.Application.Features.Categories.Mapping
{
    public static class CategoryMapper
    {
        public static CategoryDto ToDto(this Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Slug = category.Slug,
                IconUrl = category.IconUrl,
                ImageUrl = category.ImageUrl,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive,
                IsFeatured = category.IsFeatured,
                ParentCategoryId = category.ParentCategoryId,
                ParentCategoryName = category.ParentCategory?.Name,
                IsRootCategory = category.IsRootCategory,
                HasSubCategories = category.HasSubCategories,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                SubCategories = new List<CategoryDto>(),
                Properties = new List<CategoryPropertyDto>()
            };
        }

        public static IEnumerable<CategoryDto> ToDto(this IEnumerable<Category> categories)
        {
            return categories.Select(c => c.ToDto());
        }

        public static Category ToEntity(this CreateCategoryRequest request, string createdBy)
        {
            var category = new Category
            {
                Name = request.Name,
                Description = request.Description,
                Slug = request.Slug,
                IconUrl = request.IconUrl,
                ImageUrl = request.ImageUrl,
                DisplayOrder = request.DisplayOrder,
                IsActive = request.IsActive,
                IsFeatured = request.IsFeatured,
                ParentCategoryId = request.ParentCategoryId,
                CreatedBy = createdBy
            };

            // Map properties if provided
            if (request.Properties.Any())
            {
                category.CategoryProperties = request.Properties
                    .Select(p => p.ToEntity(category.Id, createdBy))
                    .ToList();
            }

            return category;
        }

        public static void UpdateEntity(this UpdateCategoryRequest request, Category category, string updatedBy)
        {
            category.Name = request.Name;
            category.Description = request.Description;
            category.Slug = request.Slug;
            category.IconUrl = request.IconUrl;
            category.ImageUrl = request.ImageUrl;
            category.DisplayOrder = request.DisplayOrder;
            category.IsActive = request.IsActive;
            category.IsFeatured = request.IsFeatured;
            category.ParentCategoryId = request.ParentCategoryId;
            category.UpdatedBy = updatedBy;
        }

        public static void UpdateProperties(this UpdateCategoryRequest request, Category category, string updatedBy)
        {
            // This method is now deprecated and will be removed
            // Property updates are now handled by the repository using ExecuteUpdate operations
            throw new NotSupportedException("Use ICategoryRepository.UpdatePropertiesAsync instead");
        }

        public static CategoryProperty ToEntity(this CategoryPropertyRequest request, Guid categoryId, string createdBy)
        {
            return new CategoryProperty
            {
                Id = request.Id ?? Guid.NewGuid(),
                CategoryId = categoryId,
                Name = request.Name,
                DisplayName = request.DisplayName,
                Description = request.Description,
                PropertyType = request.PropertyType,
                IsRequired = request.IsRequired,
                IsSearchable = request.IsSearchable,
                IsFilterable = request.IsFilterable,
                DisplayOrder = request.DisplayOrder,
                DefaultValue = request.DefaultValue,
                ValidationRules = request.ValidationRules,
                Options = request.Options.Any() ? string.Join(",", request.Options) : null,
                MinLength = request.MinLength,
                MaxLength = request.MaxLength,
                MinValue = request.MinValue,
                MaxValue = request.MaxValue,
                Placeholder = request.Placeholder,
                HelpText = request.HelpText,
                IsActive = request.IsActive,
                CreatedBy = createdBy
            };
        }

        public static void UpdateEntity(this CategoryPropertyRequest request, CategoryProperty property, string updatedBy)
        {
            property.Name = request.Name;
            property.DisplayName = request.DisplayName;
            property.Description = request.Description;
            property.PropertyType = request.PropertyType;
            property.IsRequired = request.IsRequired;
            property.IsSearchable = request.IsSearchable;
            property.IsFilterable = request.IsFilterable;
            property.DisplayOrder = request.DisplayOrder;
            property.DefaultValue = request.DefaultValue;
            property.ValidationRules = request.ValidationRules;
            property.Options = request.Options.Any() ? string.Join(",", request.Options) : null;
            property.MinLength = request.MinLength;
            property.MaxLength = request.MaxLength;
            property.MinValue = request.MinValue;
            property.MaxValue = request.MaxValue;
            property.Placeholder = request.Placeholder;
            property.HelpText = request.HelpText;
            property.IsActive = request.IsActive;
            property.UpdatedBy = updatedBy;
        }
    }
}