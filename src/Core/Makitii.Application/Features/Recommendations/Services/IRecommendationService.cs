using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Recommendations.Services
{
    public interface IRecommendationService
    {
        /// <summary>
        /// Gets personalized recommendations based on the request parameters
        /// </summary>
        /// <param name="request">The recommendation request with filters and preferences</param>
        /// <returns>A comprehensive recommendation response with metadata</returns>
        Task<Result<RecommendationResponse>> GetRecommendationsAsync(RecommendationRequest request);

        /// <summary>
        /// Gets ads similar to a specific ad
        /// </summary>
        /// <param name="adId">The source ad ID to find similar ads for</param>
        /// <param name="limit">Maximum number of similar ads to return</param>
        /// <returns>List of similar ad recommendations</returns>
        Task<Result<List<RecommendationDto>>> GetSimilarAdsAsync(Guid adId, int limit = 10);

        /// <summary>
        /// Gets recommendations based on geographic location
        /// </summary>
        /// <param name="latitude">Latitude coordinate</param>
        /// <param name="longitude">Longitude coordinate</param>
        /// <param name="radiusKm">Search radius in kilometers</param>
        /// <param name="limit">Maximum number of recommendations to return</param>
        /// <returns>List of location-based recommendations</returns>
        Task<Result<List<RecommendationDto>>> GetRecommendationsByLocationAsync(
            decimal latitude, 
            decimal longitude, 
            int radiusKm = 25, 
            int limit = 10);
    }
}