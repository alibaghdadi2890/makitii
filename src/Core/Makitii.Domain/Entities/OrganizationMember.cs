using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Domain.Entities
{
    public class OrganizationMember : BaseEntity
    {
        public Guid OrganizationId { get; set; }
        public Guid UserId { get; set; }
        public OrganizationMemberRole Role { get; set; } = OrganizationMemberRole.Member;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public string? InvitedBy { get; set; }
        public DateTime? InvitedAt { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual Organization Organization { get; set; } = null!;
        public virtual User User { get; set; } = null!;

        public bool IsOwner => Role == OrganizationMemberRole.Owner;
        public bool IsAdmin => Role == OrganizationMemberRole.Admin;
        public bool CanManageOrganization => Role == OrganizationMemberRole.Owner || Role == OrganizationMemberRole.Admin;
    }
}