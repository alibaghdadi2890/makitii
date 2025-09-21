using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Application.Common.Interfaces
{
    public interface IOrganizationRepository
    {
        // Organization CRUD operations
        Task<Result<Organization?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<Organization?>> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<Organization>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<Organization>>> GetByStatusAsync(OrganizationStatus status, CancellationToken cancellationToken = default);
        Task<Result<Organization>> CreateAsync(Organization organization, CancellationToken cancellationToken = default);
        Task<Result<Organization>> UpdateAsync(Organization organization, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(Guid id, string deletedBy, CancellationToken cancellationToken = default);

        // Organization search and pagination
        Task<Result<(IEnumerable<Organization> Organizations, int TotalCount)>> GetPaginatedAsync(
            int page, 
            int limit, 
            string? search = null, 
            OrganizationStatus? status = null,
            string? city = null,
            string? country = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default);

        // Organization member management
        Task<Result<IEnumerable<OrganizationMember>>> GetMembersAsync(Guid organizationId, CancellationToken cancellationToken = default);
        Task<Result<OrganizationMember?>> GetMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default);
        Task<Result<OrganizationMember>> AddMemberAsync(OrganizationMember member, CancellationToken cancellationToken = default);
        Task<Result<OrganizationMember>> UpdateMemberAsync(OrganizationMember member, CancellationToken cancellationToken = default);
        Task<Result> RemoveMemberAsync(Guid organizationId, Guid userId, string removedBy, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<Organization>>> GetUserOrganizationsAsync(Guid userId, CancellationToken cancellationToken = default);

        // Organization statistics
        Task<Result<int>> GetTotalCountAsync(CancellationToken cancellationToken = default);
        Task<Result<int>> GetActiveCountAsync(CancellationToken cancellationToken = default);
        Task<Result<int>> GetPendingCountAsync(CancellationToken cancellationToken = default);

        // Validation helpers
        Task<Result<bool>> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<bool>> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
        Task<Result<bool>> UserIsMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default);
        Task<Result<bool>> UserCanManageAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default);
        
        // Authorization helpers
        Task<bool> IsUserMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default);
        Task<OrganizationMemberRole?> GetUserRoleAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default);
    }
}