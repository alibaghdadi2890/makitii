using Makitii.Application.Common.DTOs;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Users.Services
{
    public interface IAdminUserService
    {
        Task<Result<PaginatedDto<AdminUserDto>>> GetAllUsersForAdminAsync(AdminUserListRequest request, CancellationToken cancellationToken = default);
        Task<Result<AdminUserDto>> GetUserForAdminAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<AdminUserDto>> ActivateUserAsync(Guid id, string adminId, CancellationToken cancellationToken = default);
        Task<Result<AdminUserDto>> DeactivateUserAsync(Guid id, string adminId, string? reason = null, CancellationToken cancellationToken = default);
        Task<Result<AdminUserDto>> UpdateUserStatusAsync(Guid id, UpdateUserStatusRequest request, string adminId, CancellationToken cancellationToken = default);
        Task<Result> DeleteUserAsync(Guid id, string adminId, CancellationToken cancellationToken = default);
        Task<Result<UserStatisticsDto>> GetUserStatisticsAsync(CancellationToken cancellationToken = default);
    }
}