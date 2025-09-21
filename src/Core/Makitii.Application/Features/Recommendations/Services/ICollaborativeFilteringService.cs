using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Recommendations.Services
{
    public interface ICollaborativeFilteringService
    {
        Task<Result<List<RecommendationDto>>> GetUserBasedRecommendationsAsync(string sessionToken, int limit = 10);
        Task<Result<List<SimilarUserRecommendationDto>>> FindSimilarUsersAsync(string sessionToken, int limit = 20);
        Task<Result<Dictionary<string, decimal>>> CalculateUserSimilarityScoresAsync(string sessionToken, List<string> candidateTokens);
        Task<Result<List<RecommendationDto>>> GetItemBasedRecommendationsAsync(string sessionToken, int limit = 10);
        Task<Result<Dictionary<Guid, decimal>>> CalculateItemSimilarityScoresAsync(Guid adId, List<Guid> candidateAdIds);
    }
}