using Microsoft.EntityFrameworkCore;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Entities;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class CategoryPropertyRepository : ICategoryPropertyRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryPropertyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryProperty>> GetByCategoryIdAsync(Guid categoryId)
        {
            return await _context.CategoryProperties
                .Where(cp => cp.CategoryId == categoryId)
                .OrderBy(cp => cp.DisplayOrder)
                .ThenBy(cp => cp.Name)
                .ToListAsync();
        }

        public async Task<CategoryProperty?> GetByIdAsync(Guid id)
        {
            return await _context.CategoryProperties
                .FirstOrDefaultAsync(cp => cp.Id == id);
        }

        public async Task<CategoryProperty> CreateAsync(CategoryProperty categoryProperty)
        {
            if (categoryProperty.Id == Guid.Empty)
            {
                categoryProperty.Id = Guid.NewGuid();
            }

            _context.CategoryProperties.Add(categoryProperty);
            await _context.SaveChangesAsync();
            return categoryProperty;
        }

        public async Task<CategoryProperty> UpdateAsync(CategoryProperty categoryProperty)
        {
            _context.CategoryProperties.Update(categoryProperty);
            await _context.SaveChangesAsync();
            return categoryProperty;
        }

        public async Task DeleteAsync(Guid id)
        {
            var categoryProperty = await _context.CategoryProperties
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(cp => cp.Id == id);
            
            if (categoryProperty != null)
            {
                _context.CategoryProperties.Remove(categoryProperty); // This will trigger soft delete via SaveChanges override
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.CategoryProperties
                .AnyAsync(cp => cp.Id == id);
        }
    }
}