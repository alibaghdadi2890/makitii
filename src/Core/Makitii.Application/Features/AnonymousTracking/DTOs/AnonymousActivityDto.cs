using Makitii.Domain.Enums;

namespace Makitii.Application.Features.AnonymousTracking.DTOs
{
    public class AnonymousActivityDto
    {
        public Guid Id { get; set; }
        public Guid AnonymousSessionId { get; set; }
        public AnonymousActivityType ActivityType { get; set; }
        public Guid? AdId { get; set; }
        public Guid? CategoryId { get; set; }
        public string? SearchQuery { get; set; }
        public string? SearchFilters { get; set; }
        public int? DwellTimeSeconds { get; set; }
        public string? ReferrerUrl { get; set; }
        public string? PageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TrackActivityRequest
    {
        public string SessionToken { get; set; } = string.Empty;
        public AnonymousActivityType ActivityType { get; set; }
        public Guid? AdId { get; set; }
        public Guid? CategoryId { get; set; }
        public string? SearchQuery { get; set; }
        public string? SearchFilters { get; set; }
        public int? DwellTimeSeconds { get; set; }
        public string? ReferrerUrl { get; set; }
        public string? PageUrl { get; set; }
        public string? AdditionalData { get; set; }
    }

    public class UserActivitySummaryDto
    {
        public string SessionToken { get; set; } = string.Empty;
        public int TotalActivities { get; set; }
        public int UniqueAdsViewed { get; set; }
        public int SearchQueries { get; set; }
        public int CategoriesBrowsed { get; set; }
        public TimeSpan TotalDwellTime { get; set; }
        public DateTime FirstActivity { get; set; }
        public DateTime LastActivity { get; set; }
        public List<CategoryInteractionDto> TopCategories { get; set; } = new();
    }

    public class CategoryInteractionDto
    {
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int InteractionCount { get; set; }
        public decimal InterestScore { get; set; }
    }
}