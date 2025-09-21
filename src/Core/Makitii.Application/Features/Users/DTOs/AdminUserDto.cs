namespace Makitii.Application.Features.Users.DTOs
{
    public class AdminUserDto
    {
        public Guid Id { get; set; }
        public string KeycloakId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public bool IsPhoneConfirmed { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? Bio { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
        
        public List<string> Roles { get; set; } = new List<string>();
        public int TotalAds { get; set; }
        public int ApprovedAds { get; set; }
        public int PendingAds { get; set; }
        public int RejectedAds { get; set; }
        public int DraftAds { get; set; }
        public DateTime? DeactivatedAt { get; set; }
        public string? DeactivatedBy { get; set; }
        public string? DeactivationReason { get; set; }
    }
}