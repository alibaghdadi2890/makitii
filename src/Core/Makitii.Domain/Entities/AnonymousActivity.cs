using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Domain.Entities
{
    public class AnonymousActivity : BaseEntity
    {
        public Guid AnonymousSessionId { get; set; }
        public AnonymousActivityType ActivityType { get; set; }
        public Guid? AdId { get; set; }
        public Guid? CategoryId { get; set; }
        public string? SearchQuery { get; set; }
        public string? SearchFilters { get; set; } // JSON string for filter data
        public int? DwellTimeSeconds { get; set; }
        public string? ReferrerUrl { get; set; }
        public string? PageUrl { get; set; }
        public string? AdditionalData { get; set; } // JSON string for additional tracking data
        
        public virtual AnonymousSession AnonymousSession { get; set; } = null!;
        public virtual Ad? Ad { get; set; }
        public virtual Category? Category { get; set; }
    }
}