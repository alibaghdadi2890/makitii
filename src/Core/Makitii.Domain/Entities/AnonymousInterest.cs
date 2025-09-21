using Makitii.Domain.Common;

namespace Makitii.Domain.Entities
{
    public class AnonymousInterest : BaseEntity
    {
        public Guid AnonymousSessionId { get; set; }
        public Guid CategoryId { get; set; }
        public int InteractionCount { get; set; } = 1;
        public decimal InterestScore { get; set; } = 1.0m; // Calculated based on various factors
        public DateTime LastInteractionAt { get; set; }
        
        public virtual AnonymousSession AnonymousSession { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;
    }
}