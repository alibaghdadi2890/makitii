namespace Makitii.Application.Features.AnonymousTracking.DTOs
{
    public class TrackSearchRequest
    {
        public string? SessionToken { get; set; }
        public string SearchQuery { get; set; } = string.Empty;
        public Guid? CategoryId { get; set; }
        public string? SearchFilters { get; set; } // JSON string for applied filters
        public int ResultsCount { get; set; }
        public string? SortBy { get; set; }
        public string? Location { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? ReferrerUrl { get; set; }
        public string? PageUrl { get; set; }
        public string? UserAgent { get; set; }
        public string? IpAddress { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
    }

    public class SearchAnalyticsDto
    {
        public string SessionToken { get; set; } = string.Empty;
        public int TotalSearches { get; set; }
        public List<PopularSearchDto> PopularQueries { get; set; } = new();
        public List<CategorySearchDto> CategorySearches { get; set; } = new();
        public DateTime FirstSearch { get; set; }
        public DateTime LastSearch { get; set; }
        public decimal AverageResultsCount { get; set; }
        public List<string> TopSearchTerms { get; set; } = new();
    }

    public class PopularSearchDto
    {
        public string Query { get; set; } = string.Empty;
        public int SearchCount { get; set; }
        public DateTime LastSearched { get; set; }
        public decimal AverageResultsCount { get; set; }
    }

    public class CategorySearchDto
    {
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int SearchCount { get; set; }
        public decimal InterestScore { get; set; }
        public DateTime LastSearched { get; set; }
    }

    public class BrowseCategoryRequest
    {
        public string? SessionToken { get; set; }
        public Guid CategoryId { get; set; }
        public int? DwellTimeSeconds { get; set; }
        public string? ReferrerUrl { get; set; }
        public string? PageUrl { get; set; }
        public string? UserAgent { get; set; }
        public string? IpAddress { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
    }

    public class ApplyFilterRequest
    {
        public string? SessionToken { get; set; }
        public Guid? CategoryId { get; set; }
        public string FilterType { get; set; } = string.Empty; // e.g., "price", "location", "condition"
        public string FilterValue { get; set; } = string.Empty;
        public string? SearchQuery { get; set; }
        public string? AllFilters { get; set; } // JSON string of all applied filters
        public string? ReferrerUrl { get; set; }
        public string? PageUrl { get; set; }
    }
}