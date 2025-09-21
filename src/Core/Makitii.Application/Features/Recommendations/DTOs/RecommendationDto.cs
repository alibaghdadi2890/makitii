using Makitii.Application.Features.Ads.DTOs;

namespace Makitii.Application.Features.Recommendations.DTOs
{
    public class RecommendationDto
    {
        public AdDto Ad { get; set; } = null!;
        public decimal Score { get; set; }
        public RecommendationReason Reason { get; set; }
        public string ReasonText { get; set; } = string.Empty;
        public Dictionary<string, object> Metadata { get; set; } = new();
    }

    public class RecommendationRequest
    {
        public string? SessionToken { get; set; }
        public Guid? UserId { get; set; }
        public int Limit { get; set; } = 10;
        public RecommendationType Type { get; set; } = RecommendationType.Mixed;
        public Guid? CategoryId { get; set; }
        public string? Location { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? MinPrice { get; set; }
        public List<Guid>? ExcludeAdIds { get; set; }
        public bool IncludeMetadata { get; set; } = true;
    }

    public class RecommendationResponse
    {
        public string SessionToken { get; set; } = string.Empty;
        public List<RecommendationDto> Recommendations { get; set; } = new();
        public RecommendationMetadata Metadata { get; set; } = new();
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public TimeSpan GenerationTime { get; set; }
    }

    public class RecommendationMetadata
    {
        public int TotalCandidates { get; set; }
        public Dictionary<RecommendationReason, int> ReasonBreakdown { get; set; } = new();
        public List<string> AlgorithmsUsed { get; set; } = new();
        public Dictionary<string, decimal> ScoreDistribution { get; set; } = new();
        public UserProfileSummary? UserProfile { get; set; }
    }

    public class UserProfileSummary
    {
        public int TotalActivities { get; set; }
        public int TopCategories { get; set; }
        public List<string> InterestCategories { get; set; } = new();
        public string? Location { get; set; }
        public DateTime LastActivity { get; set; }
        public decimal EngagementScore { get; set; }
    }

    public class SimilarUserRecommendationDto
    {
        public string SimilarSessionToken { get; set; } = string.Empty;
        public decimal SimilarityScore { get; set; }
        public List<Guid> SharedCategoryIds { get; set; } = new();
        public List<RecommendationDto> Recommendations { get; set; } = new();
    }

    public class ContentBasedRecommendationDto
    {
        public Guid SourceAdId { get; set; }
        public string SourceAdTitle { get; set; } = string.Empty;
        public List<RecommendationDto> SimilarAds { get; set; } = new();
        public Dictionary<string, decimal> SimilarityFactors { get; set; } = new();
    }

    public enum RecommendationType
    {
        Collaborative = 1,
        ContentBased = 2,
        CategoryBased = 3,
        LocationBased = 4,
        Popular = 5,
        Trending = 6,
        Mixed = 7
    }

    public enum RecommendationReason
    {
        SimilarUsers = 1,
        CategoryInterest = 2,
        SimilarAds = 3,
        LocationProximity = 4,
        PopularInCategory = 5,
        TrendingNow = 6,
        RecentlyViewed = 7,
        PriceRange = 8,
        UserBehavior = 9,
        Seasonal = 10
    }

    // A/B Testing DTOs
    public class ABTestAssignment
    {
        public string TestId { get; set; } = string.Empty;
        public string VariantId { get; set; } = string.Empty;
        public string VariantName { get; set; } = string.Empty;
        public bool IsInTest { get; set; }
        public Dictionary<string, object> Configuration { get; set; } = new();
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }

    public class ABTestConfig
    {
        public string TestId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int TrafficPercentage { get; set; } = 100;
        public Dictionary<string, ABTestVariant> Variants { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }
    }

    public class ABTestVariant
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Weight { get; set; } = 50;
        public Dictionary<string, object> Configuration { get; set; } = new();
    }

    public class TestEventData
    {
        public string TestId { get; set; } = string.Empty;
        public string VariantId { get; set; } = string.Empty;
        public string SessionToken { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty; // "recommendation_shown", "recommendation_clicked", "conversion"
        public Dictionary<string, object> Properties { get; set; } = new();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class ABTestMetrics
    {
        public string VariantId { get; set; } = string.Empty;
        public int TotalSessions { get; set; }
        public int TotalRecommendations { get; set; }
        public int TotalClicks { get; set; }
        public int TotalConversions { get; set; }
        public decimal ClickThroughRate { get; set; }
        public decimal ConversionRate { get; set; }
        public decimal EngagementScore { get; set; }
        public TimeSpan AverageSessionDuration { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}