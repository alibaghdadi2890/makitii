namespace Makitii.Application.Features.AnonymousTracking.DTOs
{
    public class AnonymousSessionDto
    {
        public Guid Id { get; set; }
        public string SessionToken { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastActivityAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public bool IsExpired { get; set; }
        public int ActivityCount { get; set; }
        public List<AnonymousInterestDto> Interests { get; set; } = new();
    }

    public class CreateAnonymousSessionRequest
    {
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public int? ExpiryHours { get; set; } = 168; // Default 7 days
    }

    public class UpdateSessionLocationRequest
    {
        public string SessionToken { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
    }
}