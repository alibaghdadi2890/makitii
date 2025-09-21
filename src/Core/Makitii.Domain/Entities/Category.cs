using Makitii.Domain.Common;

namespace Makitii.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string? IconUrl { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; }
        public Guid? ParentCategoryId { get; set; }

        public virtual Category? ParentCategory { get; set; }
        public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public virtual ICollection<Ad> Ads { get; set; } = new List<Ad>();
        public virtual ICollection<CategoryProperty> CategoryProperties { get; set; } = new List<CategoryProperty>();

        public bool IsRootCategory => ParentCategoryId == null;
        public bool HasSubCategories => SubCategories.Any();
    }
}