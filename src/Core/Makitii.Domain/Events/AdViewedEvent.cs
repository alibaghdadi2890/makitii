using Makitii.Domain.Common;

namespace Makitii.Domain.Events
{
    public class AdViewedEvent : DomainEvent
    {
        public Guid AdId { get; }
        public Guid CategoryId { get; }
        public Guid? UserId { get; }
        public string? SessionToken { get; }
        public string? IpAddress { get; }
        public string? UserAgent { get; }
        public string? Country { get; }
        public string? City { get; }
        public string? Region { get; }
        public string? ReferrerUrl { get; }
        public string? PageUrl { get; }
        public int? DwellTimeSeconds { get; }
        public bool IsAuthenticated { get; }

        public AdViewedEvent(
            Guid adId, 
            Guid categoryId, 
            Guid? userId = null,
            string? sessionToken = null,
            string? ipAddress = null,
            string? userAgent = null,
            string? country = null,
            string? city = null,
            string? region = null,
            string? referrerUrl = null,
            string? pageUrl = null,
            int? dwellTimeSeconds = null)
        {
            AdId = adId;
            CategoryId = categoryId;
            UserId = userId;
            SessionToken = sessionToken;
            IpAddress = ipAddress;
            UserAgent = userAgent;
            Country = country;
            City = city;
            Region = region;
            ReferrerUrl = referrerUrl;
            PageUrl = pageUrl;
            DwellTimeSeconds = dwellTimeSeconds;
            IsAuthenticated = userId.HasValue;
        }
    }
}