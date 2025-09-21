using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.DTOs
{
    public class OrganizationMemberDto
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid UserId { get; set; }
        public OrganizationMemberRole Role { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; }
        public string? InvitedBy { get; set; }
        public DateTime? InvitedAt { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsOwner { get; set; }
        public bool IsAdmin { get; set; }
        public bool CanManageOrganization { get; set; }

        public UserProfileDto? User { get; set; }
        public string? OrganizationName { get; set; }
    }
}