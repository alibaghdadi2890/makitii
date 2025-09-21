using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Domain.Entities
{
    public class User : BaseEntity
    {
        public string KeycloakId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public UserRole Role { get; set; } = UserRole.User;
        public bool IsEmailConfirmed { get; set; }
        public DateTime? EmailConfirmedAt { get; set; }
        public bool IsPhoneConfirmed { get; set; }
        public DateTime? PhoneConfirmedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? Bio { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? DeactivatedAt { get; set; }
        public string? DeactivatedBy { get; set; }
        public string? DeactivationReason { get; set; }

        public virtual ICollection<Ad> Ads { get; set; } = new List<Ad>();

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}