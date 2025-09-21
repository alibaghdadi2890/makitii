using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Recommendations.Services
{
    public interface IRecommendationEngine
    {
        Task<Result<RecommendationResponse>> GetRecommendationsAsync(RecommendationRequest request);
        Task<Result<RecommendationResponse>> GetCollaborativeFilteringRecommendationsAsync(string sessionToken, int limit = 10);
        Task<Result<RecommendationResponse>> GetContentBasedRecommendationsAsync(string sessionToken, int limit = 10);
        Task<Result<RecommendationResponse>> GetCategoryBasedRecommendationsAsync(string sessionToken, Guid? categoryId = null, int limit = 10);
        Task<Result<RecommendationResponse>> GetLocationBasedRecommendationsAsync(string sessionToken, string? location = null, int limit = 10);
        Task<Result<RecommendationResponse>> GetPopularRecommendationsAsync(string? sessionToken = null, int limit = 10);
        Task<Result<RecommendationResponse>> GetTrendingRecommendationsAsync(string? sessionToken = null, int limit = 10);
        Task<Result<RecommendationResponse>> GetMixedRecommendationsAsync(RecommendationRequest request);
    }
}