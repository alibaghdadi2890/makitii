using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Application.Common.Interfaces
{
    public interface IAnonymousActivityRepository
    {
        Task<AnonymousActivity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<AnonymousActivity> CreateAsync(AnonymousActivity activity, CancellationToken cancellationToken = default);
        Task<IEnumerable<AnonymousActivity>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default);
        Task<IEnumerable<AnonymousActivity>> GetBySessionAndTypeAsync(Guid sessionId, AnonymousActivityType activityType, CancellationToken cancellationToken = default);
        Task<IEnumerable<AnonymousActivity>> GetRecentBySessionAsync(Guid sessionId, int limit = 50, CancellationToken cancellationToken = default);
        Task<IEnumerable<AnonymousActivity>> GetSimilarUserActivitiesAsync(Guid sessionId, int limit = 100, CancellationToken cancellationToken = default);
        Task<Dictionary<Guid, int>> GetPopularAdsAsync(TimeSpan? timeWindow = null, int limit = 50, CancellationToken cancellationToken = default);
        Task<Dictionary<Guid, int>> GetCategoryInteractionCountsAsync(Guid sessionId, CancellationToken cancellationToken = default);
        Task DeleteOldActivitiesAsync(DateTime cutoffDate, CancellationToken cancellationToken = default);
    }
}