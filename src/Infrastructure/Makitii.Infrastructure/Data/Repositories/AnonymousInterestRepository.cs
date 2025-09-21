using Microsoft.EntityFrameworkCore;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Entities;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class AnonymousInterestRepository : IAnonymousInterestRepository
    {
        private readonly ApplicationDbContext _context;

        public AnonymousInterestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AnonymousInterest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousInterests
                .Include(i => i.AnonymousSession)
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        }

        public async Task<AnonymousInterest?> GetBySessionAndCategoryAsync(Guid sessionId, Guid categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousInterests
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.AnonymousSessionId == sessionId && i.CategoryId == categoryId, cancellationToken);
        }

        public async Task<AnonymousInterest> CreateAsync(AnonymousInterest interest, CancellationToken cancellationToken = default)
        {
            _context.AnonymousInterests.Add(interest);
            await _context.SaveChangesAsync(cancellationToken);
            return interest;
        }

        public async Task<AnonymousInterest> UpdateAsync(AnonymousInterest interest, CancellationToken cancellationToken = default)
        {
            _context.AnonymousInterests.Update(interest);
            await _context.SaveChangesAsync(cancellationToken);
            return interest;
        }

        public async Task<IEnumerable<AnonymousInterest>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousInterests
                .Where(i => i.AnonymousSessionId == sessionId)
                .Include(i => i.Category)
                .OrderByDescending(i => i.InterestScore)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<AnonymousInterest>> GetTopInterestsByCategoryAsync(Guid categoryId, int limit = 50, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousInterests
                .Where(i => i.CategoryId == categoryId)
                .Include(i => i.AnonymousSession)
                .OrderByDescending(i => i.InterestScore)
                .Take(limit)
                .ToListAsync(cancellationToken);
        }

        public async Task IncrementInteractionAsync(Guid sessionId, Guid categoryId, decimal scoreIncrement = 1.0m, CancellationToken cancellationToken = default)
        {
            var existing = await GetBySessionAndCategoryAsync(sessionId, categoryId, cancellationToken);
            
            if (existing != null)
            {
                existing.InteractionCount++;
                existing.InterestScore += scoreIncrement;
                existing.LastInteractionAt = DateTime.UtcNow;
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = "anonymous_system";
                await _context.SaveChangesAsync(cancellationToken);
            }
            else
            {
                var newInterest = new AnonymousInterest
                {
                    Id = Guid.NewGuid(),
                    AnonymousSessionId = sessionId,
                    CategoryId = categoryId,
                    InteractionCount = 1,
                    InterestScore = scoreIncrement,
                    LastInteractionAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "anonymous_system"
                };
                await CreateAsync(newInterest, cancellationToken);
            }
        }

        public async Task<Dictionary<Guid, decimal>> GetUserInterestScoresAsync(Guid sessionId, CancellationToken cancellationToken = default)
        {
            return await _context.AnonymousInterests
                .Where(i => i.AnonymousSessionId == sessionId)
                .ToDictionaryAsync(i => i.CategoryId, i => i.InterestScore, cancellationToken);
        }

        public async Task DeleteOldInterestsAsync(DateTime cutoffDate, CancellationToken cancellationToken = default)
        {
            var oldInterests = await _context.AnonymousInterests
                .Where(i => i.CreatedAt < cutoffDate)
                .ToListAsync(cancellationToken);

            if (oldInterests.Any())
            {
                _context.AnonymousInterests.RemoveRange(oldInterests);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}