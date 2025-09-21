using Makitii.Domain.Entities;

namespace Makitii.Application.Common.Interfaces
{
    public interface IAnonymousInterestRepository
    {
        Task<AnonymousInterest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<AnonymousInterest?> GetBySessionAndCategoryAsync(Guid sessionId, Guid categoryId, CancellationToken cancellationToken = default);
        Task<AnonymousInterest> CreateAsync(AnonymousInterest interest, CancellationToken cancellationToken = default);
        Task<AnonymousInterest> UpdateAsync(AnonymousInterest interest, CancellationToken cancellationToken = default);
        Task<IEnumerable<AnonymousInterest>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default);
        Task<IEnumerable<AnonymousInterest>> GetTopInterestsByCategoryAsync(Guid categoryId, int limit = 50, CancellationToken cancellationToken = default);
        Task IncrementInteractionAsync(Guid sessionId, Guid categoryId, decimal scoreIncrement = 1.0m, CancellationToken cancellationToken = default);
        Task<Dictionary<Guid, decimal>> GetUserInterestScoresAsync(Guid sessionId, CancellationToken cancellationToken = default);
        Task DeleteOldInterestsAsync(DateTime cutoffDate, CancellationToken cancellationToken = default);
    }
}