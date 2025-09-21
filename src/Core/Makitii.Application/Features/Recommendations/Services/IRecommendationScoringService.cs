using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Recommendations.Services
{
    public interface IRecommendationScoringService
    {
        Task<Result<List<RecommendationDto>>> ScoreAndRankRecommendationsAsync(
            List<RecommendationDto> recommendations, 
            string? sessionToken = null);
        
        Task<Result<decimal>> CalculateUserInterestScoreAsync(string sessionToken, Guid adId);
        Task<Result<decimal>> CalculateLocationRelevanceScoreAsync(string? userLocation, string? adLocation);
        Task<Result<decimal>> CalculatePopularityScoreAsync(Guid adId, TimeSpan? timeWindow = null);
        Task<Result<decimal>> CalculateFreshnessScoreAsync(Guid adId);
        Task<Result<decimal>> CalculatePriceRelevanceScoreAsync(decimal? userBudget, decimal adPrice);
        Task<Result<decimal>> CalculateEngagementScoreAsync(Guid adId);
        Task<Result<RecommendationDto>> ApplyBoostsAndPenaltiesAsync(RecommendationDto recommendation, string? sessionToken = null);
    }
}