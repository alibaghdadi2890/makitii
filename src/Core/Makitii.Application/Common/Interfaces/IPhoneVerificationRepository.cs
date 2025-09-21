using Makitii.Domain.Entities;

namespace Makitii.Application.Common.Interfaces
{
    public interface IPhoneVerificationRepository
    {
        Task<PhoneVerificationToken?> GetActiveTokenAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<PhoneVerificationToken> CreateTokenAsync(PhoneVerificationToken token, CancellationToken cancellationToken = default);
        Task<PhoneVerificationToken> UpdateTokenAsync(PhoneVerificationToken token, CancellationToken cancellationToken = default);
        Task<bool> DeleteTokenAsync(Guid tokenId, CancellationToken cancellationToken = default);
        Task<IEnumerable<PhoneVerificationToken>> GetExpiredTokensAsync(CancellationToken cancellationToken = default);
        Task<int> DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
    }
}