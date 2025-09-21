using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Common.Interfaces
{
    public interface IPhoneVerificationService
    {
        Task<Result<PhoneVerificationResponse>> SendVerificationCodeAsync(string phoneNumber, Guid? userId = null, CancellationToken cancellationToken = default);
        Task<Result<bool>> VerifyPhoneCodeAsync(string phoneNumber, string verificationCode, CancellationToken cancellationToken = default);
        Task<Result<bool>> IsPhoneNumberVerifiedAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<Result> CleanupExpiredTokensAsync(CancellationToken cancellationToken = default);
    }
}