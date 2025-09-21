using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.DTOs
{
    public class OrganizationRequestDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string OrganizationName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public OrganizationRequestStatus Status { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string? Comments { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? ReviewedBy { get; set; }
        public string? RejectionReason { get; set; }
        public Guid? ApprovedOrganizationId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsPending { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }

        public UserProfileDto? User { get; set; }
        public OrganizationDto? ApprovedOrganization { get; set; }
    }
}