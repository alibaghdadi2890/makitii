using Makitii.Application.Common.DTOs;
using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.Services
{
    public interface IOrganizationService
    {
        // Organization CRUD operations
        Task<Result<OrganizationDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<OrganizationDto>> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<OrganizationDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<OrganizationDto>>> GetByStatusAsync(OrganizationStatus status, CancellationToken cancellationToken = default);
        Task<Result<OrganizationDto>> CreateAsync(CreateOrganizationRequest request, string createdBy, CancellationToken cancellationToken = default);
        Task<Result<OrganizationDto>> UpdateAsync(Guid id, UpdateOrganizationRequest request, string updatedBy, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(Guid id, string deletedBy, CancellationToken cancellationToken = default);

        // Organization search and pagination
        Task<Result<PaginatedDto<OrganizationDto>>> GetPaginatedAsync(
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
        Task<Result<IEnumerable<OrganizationMemberDto>>> GetMembersAsync(Guid organizationId, CancellationToken cancellationToken = default);
        Task<Result<OrganizationMemberDto>> GetMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default);
        Task<Result<OrganizationMemberDto>> AddMemberAsync(Guid organizationId, AddMemberRequest request, string addedBy, CancellationToken cancellationToken = default);
        Task<Result<OrganizationMemberDto>> UpdateMemberRoleAsync(Guid organizationId, Guid userId, OrganizationMemberRole newRole, string updatedBy, CancellationToken cancellationToken = default);
        Task<Result> RemoveMemberAsync(Guid organizationId, Guid userId, string removedBy, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<OrganizationDto>>> GetUserOrganizationsAsync(Guid userId, CancellationToken cancellationToken = default);

        // Organization statistics
        Task<Result<OrganizationStatisticsDto>> GetStatisticsAsync(CancellationToken cancellationToken = default);

        // Validation operations
        Task<Result<bool>> CanUserManageOrganizationAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default);
        Task<Result<bool>> IsOrganizationNameAvailableAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
        Task<Result<bool>> IsUserMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default);
    }

    public class OrganizationStatisticsDto
    {
        public int TotalOrganizations { get; set; }
        public int ActiveOrganizations { get; set; }
        public int PendingOrganizations { get; set; }
        public int SuspendedOrganizations { get; set; }
        public int InactiveOrganizations { get; set; }
        public int TotalMembers { get; set; }
        public int TotalAds { get; set; }
    }
}