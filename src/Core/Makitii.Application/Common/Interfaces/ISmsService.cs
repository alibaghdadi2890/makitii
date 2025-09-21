using Makitii.Domain.Common;

namespace Makitii.Application.Common.Interfaces
{
    public interface ISmsService
    {
        Task<Result<SmsResponse>> SendVerificationCodeAsync(string phoneNumber, string verificationCode, CancellationToken cancellationToken = default);
        Task<Result<bool>> IsValidPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
    }

    public class SmsResponse
    {
        public bool Success { get; set; }
        public string MessageId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public decimal? Cost { get; set; }
    }
}