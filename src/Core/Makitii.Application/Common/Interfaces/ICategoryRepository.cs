using Makitii.Application.Features.Categories.DTOs;
using Makitii.Domain.Entities;

namespace Makitii.Application.Common.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync(bool includeInactive = false);
        Task<IEnumerable<Category>> GetRootCategoriesAsync(bool includeInactive = false);
        Task<IEnumerable<Category>> GetSubCategoriesAsync(Guid parentCategoryId, bool includeInactive = false);
        Task<Category?> GetByIdAsync(Guid id);
        Task<Category?> GetBySlugAsync(string slug);
        Task<Category> CreateAsync(Category category);
        Task<Category> UpdateAsync(Category category);
        Task ExecuteUpdateAsync(Guid id, UpdateCategoryRequest request, string updatedBy);
        Task UpdatePropertiesAsync(Guid categoryId, List<CategoryPropertyRequest> properties, string updatedBy);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
        Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null);
    }
}