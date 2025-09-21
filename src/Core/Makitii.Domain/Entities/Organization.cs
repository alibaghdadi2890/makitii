using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Domain.Entities
{
    public class Organization : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public OrganizationStatus Status { get; set; } = OrganizationStatus.Draft;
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

        public virtual ICollection<OrganizationMember> Members { get; set; } = new List<OrganizationMember>();
        public virtual ICollection<Ad> Ads { get; set; } = new List<Ad>();

        public bool IsActive => Status == OrganizationStatus.Active && !IsDeleted;
        public bool IsPending => Status == OrganizationStatus.PendingApproval;
        public bool IsSuspended => Status == OrganizationStatus.Suspended;
    }
}