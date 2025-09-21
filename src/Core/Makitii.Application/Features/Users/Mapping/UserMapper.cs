using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Entities;

namespace Makitii.Application.Features.Users.Mapping
{
    public static class UserMapper
    {
        public static UserProfileDto ToDto(this User user)
        {
            return new UserProfileDto
            {
                Id = user.Id,
                KeycloakId = user.KeycloakId,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                IsEmailConfirmed = user.IsEmailConfirmed,
                IsPhoneConfirmed = user.IsPhoneConfirmed,
                LastLoginAt = user.LastLoginAt,
                ProfileImageUrl = user.ProfileImageUrl,
                Bio = user.Bio,
                City = user.City,
                Country = user.Country,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt ?? DateTime.UtcNow
            };
        }

        public static User ToEntity(this RegisterUserRequest request)
        {
            return new User
            {
                Email = request.Email.ToLowerInvariant(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
                City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim(),
                Country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim(),
                IsActive = true,
                IsEmailConfirmed = false,
                IsPhoneConfirmed = false
            };
        }

        public static User ToEntity(this RegisterUserWithPhoneRequest request)
        {
            return new User
            {
                Email = string.IsNullOrWhiteSpace(request.Email) ? string.Empty : request.Email.ToLowerInvariant(),
                PhoneNumber = request.PhoneNumber.Trim(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim(),
                Country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim(),
                IsActive = true,
                IsEmailConfirmed = false,
                IsPhoneConfirmed = false
            };
        }

        public static AdminUserDto ToAdminDto(this User user, List<string>? roles = null, int totalAds = 0, int approvedAds = 0, int pendingAds = 0, int rejectedAds = 0, int draftAds = 0)
        {
            return new AdminUserDto
            {
                Id = user.Id,
                KeycloakId = user.KeycloakId,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                IsEmailConfirmed = user.IsEmailConfirmed,
                IsPhoneConfirmed = user.IsPhoneConfirmed,
                LastLoginAt = user.LastLoginAt,
                ProfileImageUrl = user.ProfileImageUrl,
                Bio = user.Bio,
                City = user.City,
                Country = user.Country,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt ?? DateTime.UtcNow,
                IsActive = user.IsActive,
                // Admin-specific fields
                Roles = roles ?? new List<string>(),
                TotalAds = totalAds,
                ApprovedAds = approvedAds,
                PendingAds = pendingAds,
                RejectedAds = rejectedAds,
                DraftAds = draftAds,
                DeactivatedAt = user.DeactivatedAt,
                DeactivatedBy = user.DeactivatedBy,
                DeactivationReason = user.DeactivationReason
            };
        }
    }
}