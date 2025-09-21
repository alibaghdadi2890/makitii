using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Application.Features.Users.Mapping;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.Mapping
{
    public static class OrganizationRequestMapper
    {
        public static OrganizationRequestDto ToDto(this OrganizationRequest request)
        {
            return new OrganizationRequestDto
            {
                Id = request.Id,
                UserId = request.UserId,
                OrganizationName = request.OrganizationName,
                Description = request.Description,
                ContactPhone = request.ContactPhone,
                Status = request.Status,
                StatusName = request.Status.ToString(),
                Comments = request.Comments,
                ReviewedAt = request.ReviewedAt,
                ReviewedBy = request.ReviewedBy,
                RejectionReason = request.RejectionReason,
                ApprovedOrganizationId = request.ApprovedOrganizationId,
                CreatedAt = request.CreatedAt,
                UpdatedAt = request.UpdatedAt,
                IsPending = request.IsPending,
                IsApproved = request.IsApproved,
                IsRejected = request.IsRejected,
                User = request.User?.ToDto(),
                ApprovedOrganization = request.ApprovedOrganization?.ToDto()
            };
        }

        public static OrganizationRequest ToEntity(this CreateOrganizationRequestRequest request, Guid userId)
        {
            return new OrganizationRequest
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                OrganizationName = request.OrganizationName,
                Description = request.Description,
                ContactPhone = request.ContactPhone,
                Comments = request.Comments,
                Status = OrganizationRequestStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId.ToString()
            };
        }

        public static Organization ToOrganizationEntity(this OrganizationRequest request, ApproveOrganizationRequestRequest approvalRequest, string approvedBy)
        {
            return new Organization
            {
                Id = Guid.NewGuid(),
                Name = request.OrganizationName,
                Description = request.Description,
                ContactPhone = request.ContactPhone,
                LogoUrl = approvalRequest.LogoUrl,
                Website = approvalRequest.Website,
                Address = approvalRequest.Address,
                City = approvalRequest.City,
                Country = approvalRequest.Country,
                ContactEmail = approvalRequest.ContactEmail,
                Status = OrganizationStatus.Active,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = approvedBy,
                ApprovedAt = DateTime.UtcNow,
                ApprovedBy = approvedBy
            };
        }

        public static void ApproveRequest(this OrganizationRequest request, Guid organizationId, ApproveOrganizationRequestRequest approvalRequest, string approvedBy)
        {
            request.Status = OrganizationRequestStatus.Approved;
            request.ApprovedOrganizationId = organizationId;
            request.Comments = approvalRequest.Comments;
            request.ReviewedAt = DateTime.UtcNow;
            request.ReviewedBy = approvedBy;
        }

        public static void RejectRequest(this OrganizationRequest request, RejectOrganizationRequestRequest rejectionRequest, string rejectedBy)
        {
            request.Status = OrganizationRequestStatus.Rejected;
            request.RejectionReason = rejectionRequest.RejectionReason;
            request.Comments = rejectionRequest.Comments;
            request.ReviewedAt = DateTime.UtcNow;
            request.ReviewedBy = rejectedBy;
        }
    }
}