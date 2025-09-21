using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Recommendations.Services
{
    public interface IRecommendationCacheService
    {
        /// <summary>
        /// Gets cached recommendations for a specific request
        /// </summary>
        /// <param name="request">The recommendation request</param>
        /// <returns>Cached recommendations if available, null otherwise</returns>
        Task<Result<RecommendationResponse?>> GetCachedRecommendationsAsync(RecommendationRequest request);

        /// <summary>
        /// Stores recommendations in cache for a specific request
        /// </summary>
        /// <param name="request">The recommendation request</param>
        /// <param name="response">The recommendations to cache</param>
        /// <returns>Success result if caching succeeded</returns>
        Task<Result> SetCachedRecommendationsAsync(RecommendationRequest request, RecommendationResponse response);

        /// <summary>
        /// Gets cached similar ads for a specific ad
        /// </summary>
        /// <param name="adId">The source ad ID</param>
        /// <param name="limit">Number of similar ads requested</param>
        /// <returns>Cached similar ads if available, null otherwise</returns>
        Task<Result<List<RecommendationDto>?>> GetCachedSimilarAdsAsync(Guid adId, int limit);

        /// <summary>
        /// Stores similar ads in cache
        /// </summary>
        /// <param name="adId">The source ad ID</param>
        /// <param name="limit">Number of similar ads</param>
        /// <param name="recommendations">The similar ads to cache</param>
        /// <returns>Success result if caching succeeded</returns>
        Task<Result> SetCachedSimilarAdsAsync(Guid adId, int limit, List<RecommendationDto> recommendations);

        /// <summary>
        /// Invalidates all cached recommendations for a specific session
        /// </summary>
        /// <param name="sessionToken">The session token</param>
        /// <returns>Success result if invalidation succeeded</returns>
        Task<Result> InvalidateCacheForSessionAsync(string sessionToken);

        /// <summary>
        /// Invalidates all cached data related to a specific ad
        /// </summary>
        /// <param name="adId">The ad ID</param>
        /// <returns>Success result if invalidation succeeded</returns>
        Task<Result> InvalidateCacheForAdAsync(Guid adId);

        /// <summary>
        /// Gets cache performance statistics
        /// </summary>
        /// <returns>Dictionary containing cache statistics</returns>
        Task<Result<Dictionary<string, object>>> GetCacheStatsAsync();
    }
}