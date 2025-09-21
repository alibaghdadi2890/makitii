using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Categories.DTOs
{
    public class CategoryPropertyDto
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public CategoryPropertyType PropertyType { get; set; }
        public string PropertyTypeName { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public bool IsSearchable { get; set; }
        public bool IsFilterable { get; set; }
        public int DisplayOrder { get; set; }
        public string? DefaultValue { get; set; }
        public string? ValidationRules { get; set; }
        public List<string> Options { get; set; } = new();
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public string? Placeholder { get; set; }
        public string? HelpText { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}