using Microsoft.EntityFrameworkCore;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class AnonymousActivityRepository : IAnonymousActivityRepository
    {
        private readonly ApplicationDbContext _context;

        public AnonymousActivityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AnonymousActivity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousActivities
                .Include(a => a.AnonymousSession)
                .Include(a => a.Ad)
                .Include(a => a.Category)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<AnonymousActivity> CreateAsync(AnonymousActivity activity, CancellationToken cancellationToken = default)
        {
            _context.AnonymousActivities.Add(activity);
            await _context.SaveChangesAsync(cancellationToken);
            return activity;
        }

        public async Task<IEnumerable<AnonymousActivity>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousActivities
                .Where(a => a.AnonymousSessionId == sessionId)
                .Include(a => a.Ad)
                .Include(a => a.Category)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<AnonymousActivity>> GetBySessionAndTypeAsync(Guid sessionId, AnonymousActivityType activityType, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousActivities
                .Where(a => a.AnonymousSessionId == sessionId && a.ActivityType == activityType)
                .Include(a => a.Ad)
                .Include(a => a.Category)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<AnonymousActivity>> GetRecentBySessionAsync(Guid sessionId, int limit = 50, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousActivities
                .Where(a => a.AnonymousSessionId == sessionId)
                .Include(a => a.Ad)
                .Include(a => a.Category)
                .OrderByDescending(a => a.CreatedAt)
                .Take(limit)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<AnonymousActivity>> GetSimilarUserActivitiesAsync(Guid sessionId, int limit = 100, CancellationToken cancellationToken = default)
        {
            // Get the current session's category interests
            var sessionCategoryIds = await _context.AnonymousActivities
                .Where(a => a.AnonymousSessionId == sessionId && a.CategoryId.HasValue)
                .Select(a => a.CategoryId.Value)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (!sessionCategoryIds.Any())
            {
                return new List<AnonymousActivity>();
            }

            // Find activities from other sessions in similar categories
            return await _context.AnonymousActivities
                .Where(a => a.AnonymousSessionId != sessionId && 
                           a.CategoryId.HasValue && 
                           sessionCategoryIds.Contains(a.CategoryId.Value))
                .Include(a => a.Ad)
                .Include(a => a.Category)
                .OrderByDescending(a => a.CreatedAt)
                .Take(limit)
                .ToListAsync(cancellationToken);
        }

        public async Task<Dictionary<Guid, int>> GetPopularAdsAsync(TimeSpan? timeWindow = null, int limit = 50, CancellationToken cancellationToken = default)
        {
            var query = _context.AnonymousActivities
                .Where(a => a.ActivityType == AnonymousActivityType.AdView && a.AdId.HasValue);

            if (timeWindow.HasValue)
            {
                var cutoffDate = DateTime.UtcNow.Subtract(timeWindow.Value);
                query = query.Where(a => a.CreatedAt >= cutoffDate);
            }

            return await query
                .GroupBy(a => a.AdId.Value)
                .OrderByDescending(g => g.Count())
                .Take(limit)
                .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        }

        public async Task<Dictionary<Guid, int>> GetCategoryInteractionCountsAsync(Guid sessionId, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousActivities
                .Where(a => a.AnonymousSessionId == sessionId && a.CategoryId.HasValue)
                .GroupBy(a => a.CategoryId.Value)
                .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        }

        public async Task DeleteOldActivitiesAsync(DateTime cutoffDate, CancellationToken cancellationToken = default)
        {
            var oldActivities = await _context.AnonymousActivities
                .Where(a => a.CreatedAt < cutoffDate)
                .ToListAsync(cancellationToken);

            if (oldActivities.Any())
            {
                _context.AnonymousActivities.RemoveRange(oldActivities);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}