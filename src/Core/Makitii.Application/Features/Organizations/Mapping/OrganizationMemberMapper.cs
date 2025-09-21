using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Application.Features.Users.Mapping;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.Mapping
{
    public static class OrganizationMemberMapper
    {
        public static OrganizationMemberDto ToDto(this OrganizationMember member)
        {
            return new OrganizationMemberDto
            {
                Id = member.Id,
                OrganizationId = member.OrganizationId,
                UserId = member.UserId,
                Role = member.Role,
                RoleName = member.Role.ToString(),
                JoinedAt = member.JoinedAt,
                InvitedBy = member.InvitedBy,
                InvitedAt = member.InvitedAt,
                IsActive = member.IsActive,
                CreatedAt = member.CreatedAt,
                UpdatedAt = member.UpdatedAt,
                IsOwner = member.IsOwner,
                IsAdmin = member.IsAdmin,
                CanManageOrganization = member.CanManageOrganization,
                User = member.User?.ToDto(),
                OrganizationName = member.Organization?.Name
            };
        }

        public static OrganizationMember ToEntity(this AddMemberRequest request, Guid organizationId, string addedBy)
        {
            return new OrganizationMember
            {
                Id = Guid.NewGuid(),
                OrganizationId = organizationId,
                UserId = request.UserId,
                Role = request.Role,
                JoinedAt = DateTime.UtcNow,
                InvitedBy = addedBy,
                InvitedAt = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = addedBy
            };
        }

        public static OrganizationMember CreateOwnerMember(Guid organizationId, Guid userId, string createdBy)
        {
            return new OrganizationMember
            {
                Id = Guid.NewGuid(),
                OrganizationId = organizationId,
                UserId = userId,
                Role = OrganizationMemberRole.Owner,
                JoinedAt = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };
        }

        public static void UpdateRole(this OrganizationMember member, OrganizationMemberRole newRole, string updatedBy)
        {
            if (member.Role != OrganizationMemberRole.Owner) // Prevent owner role changes
            {
                member.Role = newRole;
                member.UpdatedBy = updatedBy;
            }
        }
    }
}