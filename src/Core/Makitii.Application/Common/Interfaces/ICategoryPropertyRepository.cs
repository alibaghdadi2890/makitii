using Makitii.Domain.Entities;

namespace Makitii.Application.Common.Interfaces
{
    public interface ICategoryPropertyRepository
    {
        Task<IEnumerable<CategoryProperty>> GetByCategoryIdAsync(Guid categoryId);
        Task<CategoryProperty?> GetByIdAsync(Guid id);
        Task<CategoryProperty> CreateAsync(CategoryProperty categoryProperty);
        Task<CategoryProperty> UpdateAsync(CategoryProperty categoryProperty);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
    }
}