using Makitii.Application.Common.Events;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Common.DTOs;
using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Application.Features.Organizations.Mapping;
using Makitii.Application.Features.Organizations.Services;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;
using Makitii.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Organizations.Services
{
    public class OrganizationRequestService : IOrganizationRequestService
    {
        private readonly IOrganizationRequestRepository _requestRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserRepository _userRepository;
        private readonly IDomainEventDispatcher _eventDispatcher;
        private readonly ILogger<OrganizationRequestService> _logger;

        public OrganizationRequestService(
            IOrganizationRequestRepository requestRepository,
            IOrganizationRepository organizationRepository,
            IUserRepository userRepository,
            IDomainEventDispatcher eventDispatcher,
            ILogger<OrganizationRequestService> logger)
        {
            _requestRepository = requestRepository;
            _organizationRepository = organizationRepository;
            _userRepository = userRepository;
            _eventDispatcher = eventDispatcher;
            _logger = logger;
        }

        // Organization request CRUD operations
        public async Task<Result<OrganizationRequestDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _requestRepository.GetByIdAsync(id, cancellationToken);
                if (!result.IsSuccess)
                    return Result<OrganizationRequestDto>.Failure(result.Error);

                if (result.Value == null)
                    return Result<OrganizationRequestDto>.Failure("Organization request not found");

                return Result<OrganizationRequestDto>.Success(result.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization request by ID {RequestId}", id);
                return Result<OrganizationRequestDto>.Failure("Failed to retrieve organization request");
            }
        }

        public async Task<Result<OrganizationRequestDto?>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _requestRepository.GetByUserIdAsync(userId, cancellationToken);
                if (!result.IsSuccess)
                    return Result<OrganizationRequestDto?>.Failure(result.Error);

                return Result<OrganizationRequestDto?>.Success(result.Value?.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization request by user ID {UserId}", userId);
                return Result<OrganizationRequestDto?>.Failure("Failed to retrieve organization request");
            }
        }

        public async Task<Result<IEnumerable<OrganizationRequestDto>>> GetByUserIdAllAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _requestRepository.GetByUserIdAllAsync(userId, cancellationToken);
                if (!result.IsSuccess)
                    return Result<IEnumerable<OrganizationRequestDto>>.Failure(result.Error);

                var dtos = result.Value.Select(r => r.ToDto());
                return Result<IEnumerable<OrganizationRequestDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all organization requests by user ID {UserId}", userId);
                return Result<IEnumerable<OrganizationRequestDto>>.Failure("Failed to retrieve organization requests");
            }
        }

        public async Task<Result<PaginatedDto<OrganizationRequestDto>>> GetAllAsync(int page = 1, int limit = 20, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _requestRepository.GetPaginatedAsync(
                    page, limit, null, null, null, null, null, "desc", cancellationToken);

                if (!result.IsSuccess)
                    return Result<PaginatedDto<OrganizationRequestDto>>.Failure(result.Error);

                var dtos = result.Value.Requests.Select(r => r.ToDto());
                var paginatedResult = new PaginatedDto<OrganizationRequestDto>
                {
                    Data = dtos,
                    TotalCount = result.Value.TotalCount,
                    PageNumber = page,
                    PageSize = limit,
                    TotalPages = (int)Math.Ceiling((double)result.Value.TotalCount / limit)
                };

                return Result<PaginatedDto<OrganizationRequestDto>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all organization requests");
                return Result<PaginatedDto<OrganizationRequestDto>>.Failure("Failed to retrieve organization requests");
            }
        }

        public async Task<Result<PaginatedDto<OrganizationRequestDto>>> GetPendingRequestsAsync(int page = 1, int limit = 20, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _requestRepository.GetPaginatedAsync(
                    page, limit, null, OrganizationRequestStatus.Pending, null, null, null, "desc", cancellationToken);

                if (!result.IsSuccess)
                    return Result<PaginatedDto<OrganizationRequestDto>>.Failure(result.Error);

                var dtos = result.Value.Requests.Select(r => r.ToDto());
                var paginatedResult = new PaginatedDto<OrganizationRequestDto>
                {
                    Data = dtos,
                    TotalCount = result.Value.TotalCount,
                    PageNumber = page,
                    PageSize = limit,
                    TotalPages = (int)Math.Ceiling((double)result.Value.TotalCount / limit)
                };

                return Result<PaginatedDto<OrganizationRequestDto>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending organization requests");
                return Result<PaginatedDto<OrganizationRequestDto>>.Failure("Failed to retrieve pending organization requests");
            }
        }

        // User request submission
        public async Task<Result<OrganizationRequestDto>> SubmitRequestAsync(Guid userId, CreateOrganizationRequestRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check if user can submit a request
                var canSubmitResult = await CanUserSubmitRequestAsync(userId, cancellationToken);
                if (!canSubmitResult.IsSuccess)
                    return Result<OrganizationRequestDto>.Failure(canSubmitResult.Error);

                if (!canSubmitResult.Value)
                    return Result<OrganizationRequestDto>.Failure("User already has a pending organization request or is already part of an organization");

                // Check if organization name is available
                var nameAvailableResult = await IsOrganizationNameAvailableInRequestsAsync(request.OrganizationName, cancellationToken);
                if (!nameAvailableResult.IsSuccess)
                    return Result<OrganizationRequestDto>.Failure(nameAvailableResult.Error);

                if (!nameAvailableResult.Value)
                    return Result<OrganizationRequestDto>.Failure("An organization request with this name is already pending");

                // Create request entity
                var organizationRequest = request.ToEntity(userId);

                var result = await _requestRepository.CreateAsync(organizationRequest, cancellationToken);
                if (!result.IsSuccess)
                    return Result<OrganizationRequestDto>.Failure(result.Error);

                // Dispatch domain event
                var domainEvent = new OrganizationRequestSubmittedEvent(organizationRequest.Id, userId, request.OrganizationName);
                await _eventDispatcher.DispatchAsync(domainEvent, cancellationToken);

                return Result<OrganizationRequestDto>.Success(result.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting organization request for user {UserId}", userId);
                return Result<OrganizationRequestDto>.Failure("Failed to submit organization request");
            }
        }

        // Admin request management
        public async Task<Result<OrganizationDto>> ApproveRequestAsync(Guid requestId, ApproveOrganizationRequestRequest request, string approvedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                // Get the request
                var requestResult = await _requestRepository.GetByIdAsync(requestId, cancellationToken);
                if (!requestResult.IsSuccess)
                    return Result<OrganizationDto>.Failure(requestResult.Error);

                if (requestResult.Value == null)
                    return Result<OrganizationDto>.Failure("Organization request not found");

                var organizationRequest = requestResult.Value;

                if (organizationRequest.Status != OrganizationRequestStatus.Pending)
                    return Result<OrganizationDto>.Failure("Only pending requests can be approved");

                // Create organization from request
                var organization = organizationRequest.ToOrganizationEntity(request, approvedBy);

                var createOrgResult = await _organizationRepository.CreateAsync(organization, cancellationToken);
                if (!createOrgResult.IsSuccess)
                    return Result<OrganizationDto>.Failure(createOrgResult.Error);

                // Add user as owner member
                var ownerMember = OrganizationMemberMapper.CreateOwnerMember(organization.Id, organizationRequest.UserId, approvedBy);
                var addMemberResult = await _organizationRepository.AddMemberAsync(ownerMember, cancellationToken);
                if (!addMemberResult.IsSuccess)
                    _logger.LogWarning("Failed to add owner member to approved organization {OrganizationId}: {Error}", 
                        organization.Id, addMemberResult.Error);

                // Update request status
                organizationRequest.ApproveRequest(organization.Id, request, approvedBy);
                var updateRequestResult = await _requestRepository.UpdateAsync(organizationRequest, cancellationToken);
                if (!updateRequestResult.IsSuccess)
                    _logger.LogWarning("Failed to update approved request status {RequestId}: {Error}", 
                        requestId, updateRequestResult.Error);

                // Dispatch domain event
                var domainEvent = new OrganizationRequestApprovedEvent(
                    requestId, organizationRequest.UserId, organization.Id, organization.Name, approvedBy);
                await _eventDispatcher.DispatchAsync(domainEvent, cancellationToken);

                return Result<OrganizationDto>.Success(createOrgResult.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving organization request {RequestId}", requestId);
                return Result<OrganizationDto>.Failure("Failed to approve organization request");
            }
        }

        public async Task<Result<OrganizationRequestDto>> RejectRequestAsync(Guid requestId, RejectOrganizationRequestRequest request, string rejectedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                // Get the request
                var requestResult = await _requestRepository.GetByIdAsync(requestId, cancellationToken);
                if (!requestResult.IsSuccess)
                    return Result<OrganizationRequestDto>.Failure(requestResult.Error);

                if (requestResult.Value == null)
                    return Result<OrganizationRequestDto>.Failure("Organization request not found");

                var organizationRequest = requestResult.Value;

                if (organizationRequest.Status != OrganizationRequestStatus.Pending)
                    return Result<OrganizationRequestDto>.Failure("Only pending requests can be rejected");

                // Update request status
                organizationRequest.RejectRequest(request, rejectedBy);

                var updateResult = await _requestRepository.UpdateAsync(organizationRequest, cancellationToken);
                if (!updateResult.IsSuccess)
                    return Result<OrganizationRequestDto>.Failure(updateResult.Error);

                return Result<OrganizationRequestDto>.Success(updateResult.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting organization request {RequestId}", requestId);
                return Result<OrganizationRequestDto>.Failure("Failed to reject organization request");
            }
        }

        // Search and pagination
        public async Task<Result<PaginatedDto<OrganizationRequestDto>>> GetPaginatedAsync(
            int page,
            int limit,
            string? search = null,
            OrganizationRequestStatus? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _requestRepository.GetPaginatedAsync(
                    page, limit, search, status, fromDate, toDate, sortBy, sortOrder, cancellationToken);

                if (!result.IsSuccess)
                    return Result<PaginatedDto<OrganizationRequestDto>>.Failure(result.Error);

                var dtos = result.Value.Requests.Select(r => r.ToDto());
                var paginatedResult = new PaginatedDto<OrganizationRequestDto>
                {
                    Data = dtos,
                    TotalCount = result.Value.TotalCount,
                    PageNumber = page,
                    PageSize = limit,
                    TotalPages = (int)Math.Ceiling((double)result.Value.TotalCount / limit)
                };

                return Result<PaginatedDto<OrganizationRequestDto>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting paginated organization requests");
                return Result<PaginatedDto<OrganizationRequestDto>>.Failure("Failed to retrieve organization requests");
            }
        }

        // Organization request statistics
        public async Task<Result<OrganizationRequestStatisticsDto>> GetStatisticsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var totalResult = await _requestRepository.GetTotalCountAsync(cancellationToken);
                var pendingResult = await _requestRepository.GetPendingCountAsync(cancellationToken);
                var approvedResult = await _requestRepository.GetApprovedCountAsync(cancellationToken);
                var rejectedResult = await _requestRepository.GetRejectedCountAsync(cancellationToken);

                if (!totalResult.IsSuccess || !pendingResult.IsSuccess || !approvedResult.IsSuccess || !rejectedResult.IsSuccess)
                    return Result<OrganizationRequestStatisticsDto>.Failure("Failed to retrieve organization request statistics");

                var approvalRate = totalResult.Value > 0 
                    ? Math.Round((double)approvedResult.Value / totalResult.Value * 100, 2)
                    : 0;

                var statistics = new OrganizationRequestStatisticsDto
                {
                    TotalRequests = totalResult.Value,
                    PendingRequests = pendingResult.Value,
                    ApprovedRequests = approvedResult.Value,
                    RejectedRequests = rejectedResult.Value,
                    RequestsThisMonth = 0, // TODO: Implement this month filter
                    ApprovalRate = approvalRate,
                    AverageProcessingDays = 0 // TODO: Implement processing time calculation
                };

                return Result<OrganizationRequestStatisticsDto>.Success(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization request statistics");
                return Result<OrganizationRequestStatisticsDto>.Failure("Failed to retrieve organization request statistics");
            }
        }

        // Validation operations
        public async Task<Result<bool>> CanUserSubmitRequestAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check if user has a pending request
                var pendingRequestResult = await _requestRepository.UserHasPendingRequestAsync(userId, cancellationToken);
                if (!pendingRequestResult.IsSuccess)
                    return Result<bool>.Failure(pendingRequestResult.Error);

                if (pendingRequestResult.Value)
                    return Result<bool>.Success(false);

                // Check if user is already a member of any organization
                var userOrgsResult = await _organizationRepository.GetUserOrganizationsAsync(userId, cancellationToken);
                if (!userOrgsResult.IsSuccess)
                    return Result<bool>.Failure(userOrgsResult.Error);

                if (userOrgsResult.Value.Any())
                    return Result<bool>.Success(false);

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user can submit organization request {UserId}", userId);
                return Result<bool>.Failure("Failed to check user organization request eligibility");
            }
        }

        public async Task<Result<bool>> IsOrganizationNameAvailableInRequestsAsync(string organizationName, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check in pending requests
                var existsInRequestsResult = await _requestRepository.OrganizationNameExistsInPendingAsync(organizationName, cancellationToken);
                if (!existsInRequestsResult.IsSuccess)
                    return Result<bool>.Failure(existsInRequestsResult.Error);

                if (existsInRequestsResult.Value)
                    return Result<bool>.Success(false);

                // Check in existing organizations
                var existsInOrgsResult = await _organizationRepository.NameExistsAsync(organizationName, cancellationToken: cancellationToken);
                if (!existsInOrgsResult.IsSuccess)
                    return Result<bool>.Failure(existsInOrgsResult.Error);

                return Result<bool>.Success(!existsInOrgsResult.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking organization name availability in requests {Name}", organizationName);
                return Result<bool>.Failure("Failed to check organization name availability");
            }
        }
    }
}