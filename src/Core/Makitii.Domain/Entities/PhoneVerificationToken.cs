using Makitii.Domain.Common;

namespace Makitii.Domain.Entities
{
    public class PhoneVerificationToken : BaseEntity
    {
        public Guid? UserId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string VerificationCode { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public bool IsVerified { get; set; }
        public int Attempts { get; set; }
        public int MaxAttempts { get; set; } = 3;

        public virtual User? User { get; set; }

        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
        public bool IsValid => !IsExpired && !IsVerified && Attempts < MaxAttempts;
        public bool CanAttempt => !IsExpired && !IsVerified && Attempts < MaxAttempts;
    }
}