using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Domain.Entities
{
    public class OrganizationRequest : BaseEntity
    {
        public Guid UserId { get; set; }
        public string OrganizationName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public OrganizationRequestStatus Status { get; set; } = OrganizationRequestStatus.Pending;
        public string? Comments { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? ReviewedBy { get; set; }
        public string? RejectionReason { get; set; }
        public Guid? ApprovedOrganizationId { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual Organization? ApprovedOrganization { get; set; }

        public bool IsPending => Status == OrganizationRequestStatus.Pending;
        public bool IsApproved => Status == OrganizationRequestStatus.Approved;
        public bool IsRejected => Status == OrganizationRequestStatus.Rejected;
    }
}