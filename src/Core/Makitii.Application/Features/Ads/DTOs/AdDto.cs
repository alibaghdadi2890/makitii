using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Ads.DTOs
{
    public class AdDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public string? Currency { get; set; }
        public bool IsPriceNegotiable { get; set; }
        public AdStatus Status { get; set; }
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
        public List<string> Tags { get; set; } = new();
        public string Slug { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public AdUserDto User { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<AdPropertyDto> Properties { get; set; } = new();
        public List<AdImageDto> Images { get; set; } = new();

        // Organization information (if ad is posted by organization)
        public Guid? OrganizationId { get; set; }
        public AdOrganizationDto? Organization { get; set; }

        public bool IsActive => Status == AdStatus.Approved;
        public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
        public bool IsPending => Status == AdStatus.PendingApproval;
        public bool IsOrganizationAd => OrganizationId.HasValue;
    }

    public class AdPropertyDto
    {
        public Guid Id { get; set; }
        public Guid CategoryPropertyId { get; set; }
        public string Value { get; set; } = string.Empty;
        public string PropertyName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public CategoryPropertyType PropertyType { get; set; }
    }

    public class AdImageDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
        public string? AltText { get; set; }
    }

    public class AdUserDto
    {
        public string FullName { get; set; } = string.Empty;
        public string? City { get; set; }
        public string? Country { get; set; }
    }

    public class AdOrganizationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? Website { get; set; }
        public string? ContactPhone { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public bool IsVerified { get; set; }
    }
}