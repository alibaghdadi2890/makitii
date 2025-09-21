using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.AnonymousTracking.Services
{
    public interface IAnonymousInterestService
    {
        Task<Result<UserInterestProfileDto>> GetUserInterestProfileAsync(string sessionToken);
        Task<Result<AnonymousInterestDto>> UpdateInterestAsync(UpdateInterestRequest request);
        Task<Result<IEnumerable<AnonymousInterestDto>>> GetTopInterestsAsync(string sessionToken, int limit = 10);
        Task<Result<Dictionary<Guid, decimal>>> GetCategoryAffinityScoresAsync(string sessionToken);
        Task<Result> RecalculateInterestScoresAsync(string sessionToken);
        Task<Result<IEnumerable<string>>> GetSimilarUsersAsync(string sessionToken, int limit = 50);
        Task<Result> CleanupOldInterestsAsync(int retentionDays = 180);
    }
}