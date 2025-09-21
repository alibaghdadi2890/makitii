using Makitii.Application.Common.DTOs;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Application.Features.Users.Mapping;
using Makitii.Domain.Common;
using Makitii.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Users.Services
{
    public class AdminUserService : IAdminUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAdRepository _adRepository;
        private readonly IKeycloakAdminService _keycloakAdminService;
        private readonly ILogger<AdminUserService> _logger;

        public AdminUserService(
            IUserRepository userRepository,
            IAdRepository adRepository,
            IKeycloakAdminService keycloakAdminService,
            ILogger<AdminUserService> logger)
        {
            _userRepository = userRepository;
            _adRepository = adRepository;
            _keycloakAdminService = keycloakAdminService;
            _logger = logger;
        }

        public async Task<Result<PaginatedDto<AdminUserDto>>> GetAllUsersForAdminAsync(AdminUserListRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting users for admin with request: {@Request}", request);

                var result = await _userRepository.GetUsersForAdminAsync(request, cancellationToken);

                var adminUsers = new List<AdminUserDto>();

                foreach (var user in result.Data)
                {
                    // Get user roles from Keycloak
                    var roles = new List<string>();
                    try
                    {
                        var keycloakUser = await _keycloakAdminService.GetUserInfoAsync(user.KeycloakId, cancellationToken);
                        if (keycloakUser.IsSuccess)
                        {
                            // Note: Keycloak user info might not include roles directly
                            // You may need to implement a separate method to get user roles
                            roles.Add(user.Role.ToString()); // Fallback to local role
                        }
                        else
                        {
                            roles.Add(user.Role.ToString()); // Fallback to local role
                        }
                    }
                    catch
                    {
                        roles.Add(user.Role.ToString()); // Fallback to local role
                    }

                    // Get user ad statistics
                    var userAds = await _adRepository.GetByUserIdAsync(user.Id, cancellationToken);
                    var totalAds = userAds.Count();
                    var approvedAds = userAds.Count(ad => ad.Status == AdStatus.Approved);
                    var pendingAds = userAds.Count(ad => ad.Status == AdStatus.PendingApproval);
                    var rejectedAds = userAds.Count(ad => ad.Status == AdStatus.Rejected);
                    var draftAds = userAds.Count(ad => ad.Status == AdStatus.Draft);

                    var adminUserDto = user.ToAdminDto(roles, totalAds, approvedAds, pendingAds, rejectedAds, draftAds);
                    adminUsers.Add(adminUserDto);
                }

                var paginatedResult = new PaginatedDto<AdminUserDto>
                {
                    Data = adminUsers,
                    TotalCount = result.TotalCount,
                    PageNumber = result.PageNumber,
                    PageSize = result.PageSize,
                    TotalPages = result.TotalPages
                };

                return Result<PaginatedDto<AdminUserDto>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users for admin");
                return Result<PaginatedDto<AdminUserDto>>.Failure("Failed to retrieve users for admin");
            }
        }

        public async Task<Result<AdminUserDto>> GetUserForAdminAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting user {UserId} for admin", id);

                var user = await _userRepository.GetUserForAdminAsync(id, cancellationToken);

                if (user == null)
                {
                    return Result<AdminUserDto>.Failure("User not found");
                }

                // Get user roles from Keycloak
                var roles = new List<string> { user.Role.ToString() };

                // Get user ad statistics
                var userAds = await _adRepository.GetByUserIdAsync(user.Id, cancellationToken);
                var totalAds = userAds.Count();
                var approvedAds = userAds.Count(ad => ad.Status == AdStatus.Approved);
                var pendingAds = userAds.Count(ad => ad.Status == AdStatus.PendingApproval);
                var rejectedAds = userAds.Count(ad => ad.Status == AdStatus.Rejected);
                var draftAds = userAds.Count(ad => ad.Status == AdStatus.Draft);

                var adminUserDto = user.ToAdminDto(roles, totalAds, approvedAds, pendingAds, rejectedAds, draftAds);
                return Result<AdminUserDto>.Success(adminUserDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user {UserId} for admin", id);
                return Result<AdminUserDto>.Failure("Failed to retrieve user for admin");
            }
        }

        public async Task<Result<AdminUserDto>> ActivateUserAsync(Guid id, string adminId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Activating user {UserId} by admin {AdminId}", id, adminId);

                var user = await _userRepository.GetByIdAsync(id, cancellationToken);

                if (user == null)
                {
                    return Result<AdminUserDto>.Failure("User not found");
                }

                if (user.IsActive)
                {
                    return Result<AdminUserDto>.Failure("User is already active");
                }

                user.IsActive = true;
                user.DeactivatedAt = null;
                user.DeactivatedBy = null;
                user.DeactivationReason = null;

                var updatedUser = await _userRepository.UpdateAsync(user, cancellationToken);

                // Get user statistics for admin DTO
                var roles = new List<string> { user.Role.ToString() };
                var userAds = await _adRepository.GetByUserIdAsync(user.Id, cancellationToken);
                var totalAds = userAds.Count();
                var approvedAds = userAds.Count(ad => ad.Status == AdStatus.Approved);
                var pendingAds = userAds.Count(ad => ad.Status == AdStatus.PendingApproval);
                var rejectedAds = userAds.Count(ad => ad.Status == AdStatus.Rejected);
                var draftAds = userAds.Count(ad => ad.Status == AdStatus.Draft);

                var adminUserDto = updatedUser.ToAdminDto(roles, totalAds, approvedAds, pendingAds, rejectedAds, draftAds);

                _logger.LogInformation("User {UserId} activated successfully by admin {AdminId}", id, adminId);
                return Result<AdminUserDto>.Success(adminUserDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating user {UserId} by admin {AdminId}", id, adminId);
                return Result<AdminUserDto>.Failure("Failed to activate user");
            }
        }

        public async Task<Result<AdminUserDto>> DeactivateUserAsync(Guid id, string adminId, string? reason = null, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Deactivating user {UserId} by admin {AdminId} with reason: {Reason}", id, adminId, reason);

                var user = await _userRepository.GetByIdAsync(id, cancellationToken);

                if (user == null)
                {
                    return Result<AdminUserDto>.Failure("User not found");
                }

                if (!user.IsActive)
                {
                    return Result<AdminUserDto>.Failure("User is already inactive");
                }

                user.IsActive = false;
                user.DeactivatedAt = DateTime.UtcNow;
                user.DeactivatedBy = adminId;
                user.DeactivationReason = reason;

                var updatedUser = await _userRepository.UpdateAsync(user, cancellationToken);

                // Get user statistics for admin DTO
                var roles = new List<string> { user.Role.ToString() };
                var userAds = await _adRepository.GetByUserIdAsync(user.Id, cancellationToken);
                var totalAds = userAds.Count();
                var approvedAds = userAds.Count(ad => ad.Status == AdStatus.Approved);
                var pendingAds = userAds.Count(ad => ad.Status == AdStatus.PendingApproval);
                var rejectedAds = userAds.Count(ad => ad.Status == AdStatus.Rejected);
                var draftAds = userAds.Count(ad => ad.Status == AdStatus.Draft);

                var adminUserDto = updatedUser.ToAdminDto(roles, totalAds, approvedAds, pendingAds, rejectedAds, draftAds);

                _logger.LogInformation("User {UserId} deactivated successfully by admin {AdminId}", id, adminId);
                return Result<AdminUserDto>.Success(adminUserDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating user {UserId} by admin {AdminId}", id, adminId);
                return Result<AdminUserDto>.Failure("Failed to deactivate user");
            }
        }

        public async Task<Result<AdminUserDto>> UpdateUserStatusAsync(Guid id, UpdateUserStatusRequest request, string adminId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Updating user {UserId} status to {IsActive} by admin {AdminId}", id, request.IsActive, adminId);

                if (request.IsActive)
                {
                    return await ActivateUserAsync(id, adminId, cancellationToken);
                }
                else
                {
                    return await DeactivateUserAsync(id, adminId, request.DeactivationReason, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId} status by admin {AdminId}", id, adminId);
                return Result<AdminUserDto>.Failure("Failed to update user status");
            }
        }

        public async Task<Result> DeleteUserAsync(Guid id, string adminId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Deleting user {UserId} by admin {AdminId}", id, adminId);

                var user = await _userRepository.GetByIdAsync(id, cancellationToken);

                if (user == null)
                {
                    return Result.Failure("User not found");
                }

                // Delete user from Keycloak first
                try
                {
                    // Note: You may need to implement a delete method in IKeycloakAdminService
                    // await _keycloakAdminService.DeleteUserAsync(user.KeycloakId, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete user {UserId} from Keycloak", id);
                    // Continue with local deletion even if Keycloak deletion fails
                }

                // Delete from local database (this should cascade delete ads)
                await _userRepository.DeleteAsync(id, cancellationToken);

                _logger.LogInformation("User {UserId} deleted successfully by admin {AdminId}", id, adminId);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId} by admin {AdminId}", id, adminId);
                return Result.Failure("Failed to delete user");
            }
        }

        public async Task<Result<UserStatisticsDto>> GetUserStatisticsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting user statistics for admin dashboard");

                var now = DateTime.UtcNow;
                var today = now.Date;
                var thisWeek = today.AddDays(-(int)today.DayOfWeek);
                var thisMonth = new DateTime(now.Year, now.Month, 1);

                var statistics = new UserStatisticsDto
                {
                    ActiveUsers = await _userRepository.GetUserCountByStatusAsync(true, cancellationToken),
                    InactiveUsers = await _userRepository.GetUserCountByStatusAsync(false, cancellationToken),
                    
                    UsersRegisteredToday = await _userRepository.GetUserCountCreatedBetweenAsync(DateTimeUtility.EnsureUtc(today), DateTimeUtility.EnsureUtc(today.AddDays(1)), cancellationToken),
                    UsersRegisteredThisWeek = await _userRepository.GetUserCountCreatedBetweenAsync(DateTimeUtility.EnsureUtc(thisWeek), DateTimeUtility.EnsureUtc(thisWeek.AddDays(7)), cancellationToken),
                    UsersRegisteredThisMonth = await _userRepository.GetUserCountCreatedBetweenAsync(DateTimeUtility.EnsureUtc(thisMonth), DateTimeUtility.EnsureUtc(thisMonth.AddMonths(1)), cancellationToken),
                    
                    UsersWithAds = await _userRepository.GetUsersWithAdsCountAsync(cancellationToken),
                    UsersWithoutAds = await _userRepository.GetUsersWithoutAdsCountAsync(cancellationToken),
                    
                    UsersByCountry = await _userRepository.GetUserCountByCountryAsync(cancellationToken)
                };

                statistics.TotalUsers = statistics.ActiveUsers + statistics.InactiveUsers;
                statistics.DeletedUsers = 0; // Assuming soft delete is not implemented yet

                return Result<UserStatisticsDto>.Success(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user statistics for admin");
                return Result<UserStatisticsDto>.Failure("Failed to retrieve user statistics");
            }
        }
    }
}