using Microsoft.EntityFrameworkCore;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Categories.DTOs;
using Makitii.Domain.Entities;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync(bool includeInactive = false)
        {
            var query = _context.Categories
                .Include(c => c.ParentCategory)
                .AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(c => c.IsActive);
            }

            return await query
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetRootCategoriesAsync(bool includeInactive = false)
        {
            var query = _context.Categories
                .Where(c => c.ParentCategoryId == null)
                .AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(c => c.IsActive);
            }

            return await query
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetSubCategoriesAsync(Guid parentCategoryId, bool includeInactive = false)
        {
            var query = _context.Categories
                .Where(c => c.ParentCategoryId == parentCategoryId)
                .AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(c => c.IsActive);
            }

            return await query
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(Guid id)
        {
            return await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.CategoryProperties.Where(p => p.IsActive))
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Category?> GetBySlugAsync(string slug)
        {
            return await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.CategoryProperties.Where(p => p.IsActive))
                .FirstOrDefaultAsync(c => c.Slug == slug);
        }

        public async Task<Category> CreateAsync(Category category)
        {
            if (category.Id == Guid.Empty)
            {
                category.Id = Guid.NewGuid();
            }

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<Category> UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task ExecuteUpdateAsync(Guid id, UpdateCategoryRequest request, string updatedBy)
        {
            await _context.Categories
                .Where(c => c.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(c => c.Name, request.Name)
                    .SetProperty(c => c.Description, request.Description)
                    .SetProperty(c => c.Slug, request.Slug)
                    .SetProperty(c => c.IconUrl, request.IconUrl)
                    .SetProperty(c => c.ImageUrl, request.ImageUrl)
                    .SetProperty(c => c.DisplayOrder, request.DisplayOrder)
                    .SetProperty(c => c.IsActive, request.IsActive)
                    .SetProperty(c => c.IsFeatured, request.IsFeatured)
                    .SetProperty(c => c.ParentCategoryId, request.ParentCategoryId)
                    .SetProperty(c => c.UpdatedAt, DateTime.UtcNow)
                    .SetProperty(c => c.UpdatedBy, updatedBy));
        }

        public async Task UpdatePropertiesAsync(Guid categoryId, List<CategoryPropertyRequest> properties, string updatedBy)
        {
            // Group properties by change status
            var addedProperties = properties.Where(p => p.ChangeStatus == Domain.Enums.ChangeStatus.Added).ToList();
            var modifiedProperties = properties.Where(p => p.ChangeStatus == Domain.Enums.ChangeStatus.Modified).ToList();
            var deletedProperties = properties.Where(p => p.ChangeStatus == Domain.Enums.ChangeStatus.Deleted).ToList();

            // Handle added properties
            if (addedProperties.Any())
            {
                var newEntities = addedProperties.Select(p => new CategoryProperty
                {
                    Id = Guid.NewGuid(),
                    CategoryId = categoryId,
                    Name = p.Name,
                    DisplayName = p.DisplayName,
                    Description = p.Description,
                    PropertyType = p.PropertyType,
                    IsRequired = p.IsRequired,
                    IsSearchable = p.IsSearchable,
                    IsFilterable = p.IsFilterable,
                    DisplayOrder = p.DisplayOrder,
                    DefaultValue = p.DefaultValue,
                    ValidationRules = p.ValidationRules,
                    Options = p.Options.Any() ? string.Join(",", p.Options) : null,
                    MinLength = p.MinLength,
                    MaxLength = p.MaxLength,
                    MinValue = p.MinValue,
                    MaxValue = p.MaxValue,
                    Placeholder = p.Placeholder,
                    HelpText = p.HelpText,
                    IsActive = p.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = updatedBy
                });

                _context.CategoryProperties.AddRange(newEntities);
            }

            // Handle modified properties using ExecuteUpdate
            foreach (var modifiedProperty in modifiedProperties)
            {
                if (modifiedProperty.Id.HasValue)
                {
                    var optionsString = modifiedProperty.Options.Any() ? string.Join(",", modifiedProperty.Options) : null;
                    
                    await _context.CategoryProperties
                        .Where(p => p.Id == modifiedProperty.Id.Value)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(p => p.Name, modifiedProperty.Name)
                            .SetProperty(p => p.DisplayName, modifiedProperty.DisplayName)
                            .SetProperty(p => p.Description, modifiedProperty.Description)
                            .SetProperty(p => p.PropertyType, modifiedProperty.PropertyType)
                            .SetProperty(p => p.IsRequired, modifiedProperty.IsRequired)
                            .SetProperty(p => p.IsSearchable, modifiedProperty.IsSearchable)
                            .SetProperty(p => p.IsFilterable, modifiedProperty.IsFilterable)
                            .SetProperty(p => p.DisplayOrder, modifiedProperty.DisplayOrder)
                            .SetProperty(p => p.DefaultValue, modifiedProperty.DefaultValue)
                            .SetProperty(p => p.ValidationRules, modifiedProperty.ValidationRules)
                            .SetProperty(p => p.Options, optionsString)
                            .SetProperty(p => p.MinLength, modifiedProperty.MinLength)
                            .SetProperty(p => p.MaxLength, modifiedProperty.MaxLength)
                            .SetProperty(p => p.MinValue, modifiedProperty.MinValue)
                            .SetProperty(p => p.MaxValue, modifiedProperty.MaxValue)
                            .SetProperty(p => p.Placeholder, modifiedProperty.Placeholder)
                            .SetProperty(p => p.HelpText, modifiedProperty.HelpText)
                            .SetProperty(p => p.IsActive, modifiedProperty.IsActive)
                            .SetProperty(p => p.UpdatedAt, DateTime.UtcNow)
                            .SetProperty(p => p.UpdatedBy, updatedBy));
                }
            }

            // Handle deleted properties using ExecuteDelete
            var deletedPropertyIds = deletedProperties
                .Where(p => p.Id.HasValue)
                .Select(p => p.Id!.Value)
                .ToList();

            if (deletedPropertyIds.Any())
            {
                await _context.CategoryProperties
                    .Where(p => deletedPropertyIds.Contains(p.Id))
                    .ExecuteDeleteAsync();
            }

            // Save changes for added properties
            if (addedProperties.Any())
            {
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var category = await _context.Categories
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == id);
            
            if (category != null)
            {
                _context.Categories.Remove(category); // This will trigger soft delete via SaveChanges override
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Categories
                .AnyAsync(c => c.Id == id);
        }

        public async Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null)
        {
            var query = _context.Categories
                .Where(c => c.Slug == slug);

            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

    }
}