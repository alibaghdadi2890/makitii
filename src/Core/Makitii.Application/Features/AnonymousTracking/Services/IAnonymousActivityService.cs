using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.AnonymousTracking.Services
{
    public interface IAnonymousActivityService
    {
        Task<Result<AnonymousActivityDto>> TrackActivityAsync(TrackActivityRequest request);
        Task<Result<IEnumerable<AnonymousActivityDto>>> GetSessionActivitiesAsync(string sessionToken, int limit = 50);
        Task<Result<IEnumerable<AnonymousActivityDto>>> GetActivitiesByTypeAsync(string sessionToken, AnonymousActivityType activityType);
        Task<Result<UserActivitySummaryDto>> GetActivitySummaryAsync(string sessionToken);
        Task<Result<Dictionary<Guid, int>>> GetPopularAdsAsync(TimeSpan? timeWindow = null, int limit = 50);
        Task<Result<Dictionary<Guid, int>>> GetTrendingCategoriesAsync(TimeSpan? timeWindow = null, int limit = 20);
        Task<Result> UpdateInterestScoresAsync(string sessionToken);
        Task<Result> CleanupOldActivitiesAsync(int retentionDays = 90);
        Task<Result<AnonymousActivityDto>> TrackSearchAsync(TrackSearchRequest request);
        Task<Result<AnonymousActivityDto>> TrackCategoryBrowseAsync(BrowseCategoryRequest request);
        Task<Result<AnonymousActivityDto>> TrackFilterApplicationAsync(ApplyFilterRequest request);
        Task<Result<SearchAnalyticsDto>> GetSearchAnalyticsAsync(string sessionToken);
        Task<Result<IEnumerable<PopularSearchDto>>> GetPopularSearchQueriesAsync(int limit = 20, TimeSpan? timeWindow = null);
        Task<Result<IEnumerable<CategorySearchDto>>> GetCategorySearchStatsAsync(string sessionToken);
    }
}