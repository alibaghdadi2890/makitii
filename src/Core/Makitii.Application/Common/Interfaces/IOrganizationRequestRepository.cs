using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Application.Common.Interfaces
{
    public interface IOrganizationRequestRepository
    {
        // Basic CRUD operations
        Task<Result<OrganizationRequest?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<OrganizationRequest>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<OrganizationRequest>> CreateAsync(OrganizationRequest request, CancellationToken cancellationToken = default);
        Task<Result<OrganizationRequest>> UpdateAsync(OrganizationRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(Guid id, string deletedBy, CancellationToken cancellationToken = default);

        // User-specific operations
        Task<Result<OrganizationRequest?>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<OrganizationRequest>>> GetByUserIdAllAsync(Guid userId, CancellationToken cancellationToken = default);

        // Status-based queries
        Task<Result<IEnumerable<OrganizationRequest>>> GetByStatusAsync(OrganizationRequestStatus status, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<OrganizationRequest>>> GetPendingRequestsAsync(CancellationToken cancellationToken = default);

        // Search and pagination
        Task<Result<(IEnumerable<OrganizationRequest> Requests, int TotalCount)>> GetPaginatedAsync(
            int page,
            int limit,
            string? search = null,
            OrganizationRequestStatus? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default);

        // Statistics
        Task<Result<int>> GetTotalCountAsync(CancellationToken cancellationToken = default);
        Task<Result<int>> GetPendingCountAsync(CancellationToken cancellationToken = default);
        Task<Result<int>> GetApprovedCountAsync(CancellationToken cancellationToken = default);
        Task<Result<int>> GetRejectedCountAsync(CancellationToken cancellationToken = default);

        // Validation helpers
        Task<Result<bool>> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<bool>> UserHasPendingRequestAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Result<bool>> OrganizationNameExistsInPendingAsync(string organizationName, CancellationToken cancellationToken = default);
    }
}