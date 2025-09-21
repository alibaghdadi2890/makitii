using Microsoft.EntityFrameworkCore;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Entities;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class AnonymousSessionRepository : IAnonymousSessionRepository
    {
        private readonly ApplicationDbContext _context;

        public AnonymousSessionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AnonymousSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousSessions
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public async Task<AnonymousSession?> GetByTokenAsync(string sessionToken, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousSessions
                .FirstOrDefaultAsync(s => s.SessionToken == sessionToken, cancellationToken);
        }

        public async Task<AnonymousSession?> GetByTokenWithDetailsAsync(string sessionToken, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousSessions
                .Include(s => s.Activities.OrderByDescending(a => a.CreatedAt).Take(50))
                .Include(s => s.Interests)
                    .ThenInclude(i => i.Category)
                .FirstOrDefaultAsync(s => s.SessionToken == sessionToken, cancellationToken);
        }

        public async Task<AnonymousSession> CreateAsync(AnonymousSession session, CancellationToken cancellationToken = default)
        {
            _context.AnonymousSessions.Add(session);
            await _context.SaveChangesAsync(cancellationToken);
            return session;
        }

        public async Task<AnonymousSession> UpdateAsync(AnonymousSession session, CancellationToken cancellationToken = default)
        {
            _context.AnonymousSessions.Update(session);
            await _context.SaveChangesAsync(cancellationToken);
            return session;
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var session = await GetByIdAsync(id, cancellationToken);
            if (session != null)
            {
                _context.AnonymousSessions.Remove(session);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<bool> ExistsAsync(string sessionToken, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousSessions
                .AnyAsync(s => s.SessionToken == sessionToken, cancellationToken);
        }

        public async Task<IEnumerable<AnonymousSession>> GetExpiredSessionsAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            return await _context.AnonymousSessions
                .Where(s => s.ExpiresAt.HasValue && s.ExpiresAt.Value < now)
                .ToListAsync(cancellationToken);
        }

        public async Task DeleteExpiredSessionsAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var expiredSessions = await _context.AnonymousSessions
                .Where(s => s.ExpiresAt.HasValue && s.ExpiresAt.Value < now)
                .ToListAsync(cancellationToken);

            if (expiredSessions.Any())
            {
                _context.AnonymousSessions.RemoveRange(expiredSessions);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task UpdateLastActivityAsync(string sessionToken, CancellationToken cancellationToken = default)
        {
            var session = await GetByTokenAsync(sessionToken, cancellationToken);
            if (session != null)
            {
                session.LastActivityAt = DateTime.UtcNow;
                session.UpdatedAt = DateTime.UtcNow;
                session.UpdatedBy = "anonymous_system";
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}