namespace Makitii.Application.Features.Ads.DTOs
{
    public class CreateAdRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public string? Currency { get; set; }
        public bool IsPriceNegotiable { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public string? Location { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Tags { get; set; }
        public Guid CategoryId { get; set; }
        public List<AdPropertyRequest> Properties { get; set; } = new();
        public List<AdImageMetadataRequest> Images { get; set; } = new();
        public DateTime? ExpiresAt { get; set; }
        
        // Optional organization context (for admin creating ads on behalf of organization)
        public Guid? OrganizationId { get; set; }

        public bool IsOrganizationAd() => OrganizationId.HasValue;
    }

    public class AdPropertyRequest
    {
        public Guid CategoryPropertyId { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}