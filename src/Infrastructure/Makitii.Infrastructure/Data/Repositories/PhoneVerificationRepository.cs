using Microsoft.EntityFrameworkCore;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Entities;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class PhoneVerificationRepository : IPhoneVerificationRepository
    {
        private readonly ApplicationDbContext _context;

        public PhoneVerificationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PhoneVerificationToken?> GetActiveTokenAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            return await _context.PhoneVerificationTokens
                .Where(t => t.PhoneNumber == phoneNumber && 
                           !t.IsVerified && 
                           t.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<PhoneVerificationToken> CreateTokenAsync(PhoneVerificationToken token, CancellationToken cancellationToken = default)
        {
            _context.PhoneVerificationTokens.Add(token);
            await _context.SaveChangesAsync(cancellationToken);
            return token;
        }

        public async Task<PhoneVerificationToken> UpdateTokenAsync(PhoneVerificationToken token, CancellationToken cancellationToken = default)
        {
            _context.PhoneVerificationTokens.Update(token);
            await _context.SaveChangesAsync(cancellationToken);
            return token;
        }

        public async Task<bool> DeleteTokenAsync(Guid tokenId, CancellationToken cancellationToken = default)
        {
            var token = await _context.PhoneVerificationTokens
                .FirstOrDefaultAsync(t => t.Id == tokenId, cancellationToken);

            if (token == null)
                return false;

            _context.PhoneVerificationTokens.Remove(token);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<IEnumerable<PhoneVerificationToken>> GetExpiredTokensAsync(CancellationToken cancellationToken = default)
        {
            return await _context.PhoneVerificationTokens
                .Where(t => t.ExpiresAt <= DateTime.UtcNow)
                .ToListAsync(cancellationToken);
        }

        public async Task<int> DeleteExpiredTokensAsync(CancellationToken cancellationToken = default)
        {
            var expiredTokens = await _context.PhoneVerificationTokens
                .Where(t => t.ExpiresAt <= DateTime.UtcNow)
                .ToListAsync(cancellationToken);

            if (!expiredTokens.Any())
                return 0;

            _context.PhoneVerificationTokens.RemoveRange(expiredTokens);
            await _context.SaveChangesAsync(cancellationToken);
            return expiredTokens.Count;
        }
    }
}