using Makitii.Application.Common.DTOs;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Entities;

namespace Makitii.Application.Common.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<User?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<User?> GetByKeycloakIdAsync(string keycloakId, CancellationToken cancellationToken = default);
        Task<User> CreateAsync(User user, CancellationToken cancellationToken = default);
        Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
        Task<bool> PhoneNumberExistsAsync(string phoneNumber, Guid? excludeId = null, CancellationToken cancellationToken = default);
        Task<bool> KeycloakIdExistsAsync(string keycloakId, Guid? excludeId = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<User>> GetUsersNeedingSyncAsync(CancellationToken cancellationToken = default);

        // Admin-specific methods
        Task<PaginatedDto<User>> GetUsersForAdminAsync(AdminUserListRequest request, CancellationToken cancellationToken = default);
        Task<User?> GetUserForAdminAsync(Guid id, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetUserCountByStatusAsync(bool isActive, CancellationToken cancellationToken = default);
        Task<int> GetUserCountCreatedBetweenAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
        Task<int> GetUsersWithAdsCountAsync(CancellationToken cancellationToken = default);
        Task<int> GetUsersWithoutAdsCountAsync(CancellationToken cancellationToken = default);
        Task<Dictionary<string, int>> GetUserCountByCountryAsync(CancellationToken cancellationToken = default);
    }
}