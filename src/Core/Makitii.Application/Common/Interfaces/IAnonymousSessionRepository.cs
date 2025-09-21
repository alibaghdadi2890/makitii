using Makitii.Domain.Entities;

namespace Makitii.Application.Common.Interfaces
{
    public interface IAnonymousSessionRepository
    {
        Task<AnonymousSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<AnonymousSession?> GetByTokenAsync(string sessionToken, CancellationToken cancellationToken = default);
        Task<AnonymousSession?> GetByTokenWithDetailsAsync(string sessionToken, CancellationToken cancellationToken = default);
        Task<AnonymousSession> CreateAsync(AnonymousSession session, CancellationToken cancellationToken = default);
        Task<AnonymousSession> UpdateAsync(AnonymousSession session, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(string sessionToken, CancellationToken cancellationToken = default);
        Task<IEnumerable<AnonymousSession>> GetExpiredSessionsAsync(CancellationToken cancellationToken = default);
        Task DeleteExpiredSessionsAsync(CancellationToken cancellationToken = default);
        Task UpdateLastActivityAsync(string sessionToken, CancellationToken cancellationToken = default);
    }
}