using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Domain.Entities
{
    public class Ad : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public string? Currency { get; set; }
        public bool IsPriceNegotiable { get; set; }
        public AdStatus Status { get; set; } = AdStatus.Draft;
        public DateTime? PublishedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public int ViewsCount { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public string? Location { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime? FeaturedUntil { get; set; }
        public bool IsUrgent { get; set; }
        public DateTime? UrgentUntil { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string? RejectedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public string? Tags { get; set; }
        public string Slug { get; set; } = string.Empty;

        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid? OrganizationId { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;
        public virtual Organization? Organization { get; set; }
        public virtual ICollection<AdImage> Images { get; set; } = new List<AdImage>();
        public virtual ICollection<AdProperty> Properties { get; set; } = new List<AdProperty>();

        public bool IsActive => Status == AdStatus.Approved && !IsDeleted;
        public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
        public bool IsPending => Status == AdStatus.PendingApproval;
        public bool IsOrganizationAd => OrganizationId.HasValue;

        public List<string> GetTagsList()
        {
            if (string.IsNullOrEmpty(Tags))
                return new List<string>();

            return Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(t => t.Trim())
                      .ToList();
        }
    }
}