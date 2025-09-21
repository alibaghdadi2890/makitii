namespace Makitii.Application.Features.Ads.DTOs
{
    public class TrackAdViewRequest
    {
        public string? SessionToken { get; set; }
        public int? DwellTimeSeconds { get; set; }
        public string? ReferrerUrl { get; set; }
        public string? PageUrl { get; set; }
        public string? UserAgent { get; set; }
        public string? IpAddress { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
    }
}