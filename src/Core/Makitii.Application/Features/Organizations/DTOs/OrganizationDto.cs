using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.DTOs
{
    public class OrganizationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public OrganizationStatus Status { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? ContactEmail { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? SuspendedAt { get; set; }
        public string? SuspendedBy { get; set; }
        public string? SuspensionReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }

        public bool IsActive { get; set; }
        public bool IsPending { get; set; }
        public bool IsSuspended { get; set; }

        public IEnumerable<OrganizationMemberDto> Members { get; set; } = new List<OrganizationMemberDto>();
        public int TotalMembers { get; set; }
        public int TotalAds { get; set; }
    }
}