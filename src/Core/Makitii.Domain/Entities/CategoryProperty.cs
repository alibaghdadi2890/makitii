using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Domain.Entities
{
    public class CategoryProperty : BaseEntity
    {
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public CategoryPropertyType PropertyType { get; set; }
        public bool IsRequired { get; set; }
        public bool IsSearchable { get; set; }
        public bool IsFilterable { get; set; }
        public int DisplayOrder { get; set; }
        public string? DefaultValue { get; set; }
        public string? ValidationRules { get; set; }
        public string? Options { get; set; }
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public string? Placeholder { get; set; }
        public string? HelpText { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual Category Category { get; set; } = null!;
        public virtual ICollection<AdProperty> AdProperties { get; set; } = new List<AdProperty>();

        public List<string> GetOptionsAsList()
        {
            if (string.IsNullOrEmpty(Options))
                return new List<string>();

            return Options.Split(',', StringSplitOptions.RemoveEmptyEntries)
                         .Select(o => o.Trim())
                         .ToList();
        }

        public bool RequiresOptions()
        {
            return PropertyType is CategoryPropertyType.Dropdown 
                                or CategoryPropertyType.MultiSelect 
                                or CategoryPropertyType.Radio 
                                or CategoryPropertyType.Checkbox;
        }

        public bool RequiresNumericValidation()
        {
            return PropertyType is CategoryPropertyType.Number 
                                or CategoryPropertyType.Currency 
                                or CategoryPropertyType.Range;
        }

        public bool RequiresLengthValidation()
        {
            return PropertyType is CategoryPropertyType.Text 
                                or CategoryPropertyType.Email 
                                or CategoryPropertyType.Phone 
                                or CategoryPropertyType.Url;
        }

        public bool IsValidConfiguration()
        {
            // Validate that required fields are present based on property type
            if (RequiresOptions() && GetOptionsAsList().Count == 0)
                return false;

            if (RequiresNumericValidation() && MinValue.HasValue && MaxValue.HasValue && MinValue > MaxValue)
                return false;

            if (RequiresLengthValidation() && MinLength.HasValue && MaxLength.HasValue && MinLength > MaxLength)
                return false;

            return true;
        }

        public string GetValidationSummary()
        {
            var validations = new List<string>();

            if (IsRequired)
                validations.Add("Required");

            if (RequiresLengthValidation())
            {
                if (MinLength.HasValue && MaxLength.HasValue)
                    validations.Add($"Length: {MinLength}-{MaxLength}");
                else if (MinLength.HasValue)
                    validations.Add($"Min length: {MinLength}");
                else if (MaxLength.HasValue)
                    validations.Add($"Max length: {MaxLength}");
            }

            if (RequiresNumericValidation())
            {
                if (MinValue.HasValue && MaxValue.HasValue)
                    validations.Add($"Range: {MinValue}-{MaxValue}");
                else if (MinValue.HasValue)
                    validations.Add($"Min: {MinValue}");
                else if (MaxValue.HasValue)
                    validations.Add($"Max: {MaxValue}");
            }

            return string.Join(", ", validations);
        }
    }
}