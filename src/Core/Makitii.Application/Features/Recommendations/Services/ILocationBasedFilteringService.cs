using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Recommendations.Services
{
    public interface ILocationBasedFilteringService
    {
        /// <summary>
        /// Gets location-based recommendations for a user session
        /// </summary>
        /// <param name="sessionToken">Anonymous session token</param>
        /// <param name="userLocation">Optional specific location to use instead of session location</param>
        /// <param name="maxDistance">Maximum distance in kilometers for nearby ads</param>
        /// <param name="limit">Maximum number of recommendations to return</param>
        /// <returns>List of location-based recommendations</returns>
        Task<Result<List<RecommendationDto>>> GetLocationBasedRecommendationsAsync(
            string sessionToken, 
            string? userLocation = null, 
            int maxDistance = 50, 
            int limit = 10);

        /// <summary>
        /// Gets ads near specific coordinates
        /// </summary>
        /// <param name="latitude">Latitude coordinate</param>
        /// <param name="longitude">Longitude coordinate</param>
        /// <param name="radiusKm">Search radius in kilometers</param>
        /// <param name="limit">Maximum number of ads to return</param>
        /// <returns>List of nearby ad recommendations</returns>
        Task<Result<List<RecommendationDto>>> GetNearbyAdsAsync(
            decimal latitude, 
            decimal longitude, 
            int radiusKm = 25, 
            int limit = 10);

        /// <summary>
        /// Calculates location relevance score between user location and ad location
        /// </summary>
        /// <param name="userLocation">User's location (city, region, country)</param>
        /// <param name="adLocation">Ad's location (city, region, country)</param>
        /// <returns>Relevance score from 0.0 to 1.0</returns>
        Task<Result<decimal>> CalculateLocationRelevanceAsync(string? userLocation, string? adLocation);
    }
}