using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Application.Common.DTOs;
using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.Services
{
    public interface IOrganizationRequestService
    {
        // Organization request CRUD operations
        Task<Result<OrganizationRequestDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<OrganizationRequestDto?>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<OrganizationRequestDto>>> GetByUserIdAllAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Result<PaginatedDto<OrganizationRequestDto>>> GetAllAsync(int page = 1, int limit = 20, CancellationToken cancellationToken = default);
        Task<Result<PaginatedDto<OrganizationRequestDto>>> GetPendingRequestsAsync(int page = 1, int limit = 20, CancellationToken cancellationToken = default);

        // User request submission
        Task<Result<OrganizationRequestDto>> SubmitRequestAsync(Guid userId, CreateOrganizationRequestRequest request, CancellationToken cancellationToken = default);

        // Admin request management
        Task<Result<OrganizationDto>> ApproveRequestAsync(Guid requestId, ApproveOrganizationRequestRequest request, string approvedBy, CancellationToken cancellationToken = default);
        Task<Result<OrganizationRequestDto>> RejectRequestAsync(Guid requestId, RejectOrganizationRequestRequest request, string rejectedBy, CancellationToken cancellationToken = default);

        // Search and pagination
        Task<Result<PaginatedDto<OrganizationRequestDto>>> GetPaginatedAsync(
            int page,
            int limit,
            string? search = null,
            OrganizationRequestStatus? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default);

        // Organization request statistics
        Task<Result<OrganizationRequestStatisticsDto>> GetStatisticsAsync(CancellationToken cancellationToken = default);

        // Validation operations
        Task<Result<bool>> CanUserSubmitRequestAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Result<bool>> IsOrganizationNameAvailableInRequestsAsync(string organizationName, CancellationToken cancellationToken = default);
    }

    public class OrganizationRequestStatisticsDto
    {
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public int RequestsThisMonth { get; set; }
        public double ApprovalRate { get; set; }
        public int AverageProcessingDays { get; set; }
    }
}