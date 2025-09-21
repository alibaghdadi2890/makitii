using Makitii.Application.Features.Categories.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Categories.Services
{
    public interface ICategoryService
    {
        Task<Result<IEnumerable<CategoryDto>>> GetAllCategoriesAsync(bool includeInactive = false);
        Task<Result<IEnumerable<CategoryDto>>> GetRootCategoriesAsync(bool includeInactive = false);
        Task<Result<IEnumerable<CategoryDto>>> GetSubCategoriesAsync(Guid parentCategoryId, bool includeInactive = false);
        Task<Result<CategoryDto>> GetCategoryByIdAsync(Guid id);
        Task<Result<CategoryDto>> GetCategoryBySlugAsync(string slug);
        Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request);
        Task<Result<CategoryDto>> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request);
        Task<Result> DeleteCategoryAsync(Guid id);
    }
}