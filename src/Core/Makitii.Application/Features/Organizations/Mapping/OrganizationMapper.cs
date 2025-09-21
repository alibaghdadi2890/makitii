using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Application.Features.Users.Mapping;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.Mapping
{
    public static class OrganizationMapper
    {
        public static OrganizationDto ToDto(this Organization organization)
        {
            return new OrganizationDto
            {
                Id = organization.Id,
                Name = organization.Name,
                Description = organization.Description,
                ContactPhone = organization.ContactPhone,
                LogoUrl = organization.LogoUrl,
                Status = organization.Status,
                StatusName = organization.Status.ToString(),
                Website = organization.Website,
                Address = organization.Address,
                City = organization.City,
                Country = organization.Country,
                ContactEmail = organization.ContactEmail,
                ApprovedAt = organization.ApprovedAt,
                ApprovedBy = organization.ApprovedBy,
                SuspendedAt = organization.SuspendedAt,
                SuspendedBy = organization.SuspendedBy,
                SuspensionReason = organization.SuspensionReason,
                CreatedAt = organization.CreatedAt,
                UpdatedAt = organization.UpdatedAt,
                CreatedBy = organization.CreatedBy,
                UpdatedBy = organization.UpdatedBy,
                IsActive = organization.IsActive,
                IsPending = organization.IsPending,
                IsSuspended = organization.IsSuspended,
                Members = organization.Members?.Select(m => m.ToDto()) ?? new List<OrganizationMemberDto>(),
                TotalMembers = organization.Members?.Count(m => !m.IsDeleted && m.IsActive) ?? 0,
                TotalAds = organization.Ads?.Count(a => !a.IsDeleted) ?? 0
            };
        }

        public static Organization ToEntity(this CreateOrganizationRequest request, string createdBy)
        {
            return new Organization
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                ContactPhone = request.ContactPhone,
                LogoUrl = request.LogoTempId,
                Website = request.Website,
                Address = request.Address,
                City = request.City,
                Country = request.Country,
                ContactEmail = request.ContactEmail,
                Status = OrganizationStatus.Active, // Direct creation by admin is auto-approved
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy,
                ApprovedAt = DateTime.UtcNow,
                ApprovedBy = createdBy
            };
        }

        public static void UpdateFromDto(this Organization organization, UpdateOrganizationRequest request, string updatedBy)
        {
            organization.Name = request.Name;
            organization.Description = request.Description;
            organization.ContactPhone = request.ContactPhone;
            organization.LogoUrl = request.LogoUrl;
            organization.Website = request.Website;
            organization.Address = request.Address;
            organization.City = request.City;
            organization.Country = request.Country;
            organization.ContactEmail = request.ContactEmail;
            organization.UpdatedBy = updatedBy;

            // Handle status changes
            if (request.Status.HasValue && request.Status.Value != organization.Status)
            {
                var previousStatus = organization.Status;
                organization.Status = request.Status.Value;

                switch (request.Status.Value)
                {
                    case OrganizationStatus.Active:
                        if (previousStatus == OrganizationStatus.Suspended)
                        {
                            organization.SuspendedAt = null;
                            organization.SuspendedBy = null;
                            organization.SuspensionReason = null;
                        }
                        if (previousStatus == OrganizationStatus.PendingApproval)
                        {
                            organization.ApprovedAt = DateTime.UtcNow;
                            organization.ApprovedBy = updatedBy;
                        }
                        break;
                    case OrganizationStatus.Suspended:
                        organization.SuspendedAt = DateTime.UtcNow;
                        organization.SuspendedBy = updatedBy;
                        organization.SuspensionReason = request.SuspensionReason;
                        break;
                }
            }
        }
    }
}