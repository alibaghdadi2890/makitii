using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Recommendations.Services
{
    public interface IContentBasedFilteringService
    {
        Task<Result<List<RecommendationDto>>> GetContentBasedRecommendationsAsync(string sessionToken, int limit = 10);
        Task<Result<List<RecommendationDto>>> GetSimilarAdsAsync(Guid adId, int limit = 10);
        Task<Result<Dictionary<Guid, decimal>>> CalculateAdSimilarityScoresAsync(Guid sourceAdId, List<Guid> candidateAdIds);
        Task<Result<List<RecommendationDto>>> GetCategoryBasedRecommendationsAsync(string sessionToken, Guid? categoryId = null, int limit = 10);
        Task<Result<decimal>> CalculateContentSimilarityAsync(Guid adId1, Guid adId2);
    }
}