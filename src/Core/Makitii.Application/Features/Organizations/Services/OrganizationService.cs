using Makitii.Application.Common.Authorization.Extensions;
using Makitii.Application.Common.DTOs;
using Makitii.Application.Common.Events;
using Makitii.Application.Common.Interfaces;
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
    public class OrganizationService : IOrganizationService
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserRepository _userRepository;
        private readonly IDomainEventDispatcher _eventDispatcher;
        private readonly ICurrentUserService _currentUserService;
        private readonly IImageUploadService _imageUploadService;
        private readonly ILogger<OrganizationService> _logger;

        public OrganizationService(
            IOrganizationRepository organizationRepository,
            IUserRepository userRepository,
            IDomainEventDispatcher eventDispatcher,
            ICurrentUserService currentUserService,
            IImageUploadService imageUploadService,
            ILogger<OrganizationService> logger)
        {
            _organizationRepository = organizationRepository;
            _userRepository = userRepository;
            _eventDispatcher = eventDispatcher;
            _currentUserService = currentUserService;
            _imageUploadService = imageUploadService;
            _logger = logger;
        }

        // Organization CRUD operations
        public async Task<Result<OrganizationDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _organizationRepository.GetByIdAsync(id, cancellationToken);
                if (!result.IsSuccess)
                    return Result<OrganizationDto>.Failure(result.Error);

                if (result.Value == null)
                    return Result<OrganizationDto>.Failure("Organization not found");

                return Result<OrganizationDto>.Success(result.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization by ID {OrganizationId}", id);
                return Result<OrganizationDto>.Failure("Failed to retrieve organization");
            }
        }

        public async Task<Result<OrganizationDto>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _organizationRepository.GetByNameAsync(name, cancellationToken);
                if (!result.IsSuccess)
                    return Result<OrganizationDto>.Failure(result.Error);

                if (result.Value == null)
                    return Result<OrganizationDto>.Failure("Organization not found");

                return Result<OrganizationDto>.Success(result.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization by name {Name}", name);
                return Result<OrganizationDto>.Failure("Failed to retrieve organization");
            }
        }

        public async Task<Result<IEnumerable<OrganizationDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _organizationRepository.GetAllAsync(cancellationToken);
                if (!result.IsSuccess)
                    return Result<IEnumerable<OrganizationDto>>.Failure(result.Error);

                var dtos = result.Value.Select(o => o.ToDto());
                return Result<IEnumerable<OrganizationDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all organizations");
                return Result<IEnumerable<OrganizationDto>>.Failure("Failed to retrieve organizations");
            }
        }

        public async Task<Result<IEnumerable<OrganizationDto>>> GetByStatusAsync(OrganizationStatus status, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _organizationRepository.GetByStatusAsync(status, cancellationToken);
                if (!result.IsSuccess)
                    return Result<IEnumerable<OrganizationDto>>.Failure(result.Error);

                var dtos = result.Value.Select(o => o.ToDto());
                return Result<IEnumerable<OrganizationDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organizations by status {Status}", status);
                return Result<IEnumerable<OrganizationDto>>.Failure("Failed to retrieve organizations");
            }
        }

        public async Task<Result<OrganizationDto>> CreateAsync(CreateOrganizationRequest request, string createdBy, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check if name is available
                var nameAvailableResult = await IsOrganizationNameAvailableAsync(request.Name, cancellationToken: cancellationToken);
                if (!nameAvailableResult.IsSuccess)
                    return Result<OrganizationDto>.Failure(nameAvailableResult.Error);

                if (!nameAvailableResult.Value)
                    return Result<OrganizationDto>.Failure("Organization name is already taken");

                if (!string.IsNullOrEmpty(request.LogoTempId))
                {
                    var logoResult = await _imageUploadService.MoveLogoToPermanentAsync(request.LogoTempId, cancellationToken);
                    if(logoResult.IsSuccess)
                    {
                        request.LogoTempId = logoResult.Value.ImageUrl;
                        _logger.LogInformation("Successfully processed logo for new organization {TempId} -> {LogoUrl}",
                            request.LogoTempId, logoResult.Value.ImageUrl);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to process logo for new organization: {Error}", logoResult.Error);
                    }
                }

                // Create organization entity
                var organization = request.ToEntity(createdBy);

                // Create organization
                var createResult = await _organizationRepository.CreateAsync(organization, cancellationToken);
                if (!createResult.IsSuccess)
                    return Result<OrganizationDto>.Failure(createResult.Error);

                // Add initial member if specified
                if (request.InitialMemberId.HasValue)
                {
                    var memberResult = await AddMemberAsync(
                        organization.Id,
                        new AddMemberRequest
                        {
                            UserId = request.InitialMemberId.Value,
                            Role = OrganizationMemberRole.Owner
                        },
                        createdBy,
                        cancellationToken);

                    if (!memberResult.IsSuccess)
                        _logger.LogWarning("Failed to add initial member to organization {OrganizationId}: {Error}", 
                            organization.Id, memberResult.Error);
                }

                // Dispatch domain event
                var domainEvent = new OrganizationCreatedEvent(organization.Id, organization.Name, createdBy);
                await _eventDispatcher.DispatchAsync(domainEvent, cancellationToken);

                return Result<OrganizationDto>.Success(createResult.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating organization {Name}", request.Name);
                return Result<OrganizationDto>.Failure("Failed to create organization");
            }
        }

        public async Task<Result<OrganizationDto>> UpdateAsync(Guid id, UpdateOrganizationRequest request, string updatedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                // Get existing organization
                var getResult = await _organizationRepository.GetByIdAsync(id, cancellationToken);
                if (!getResult.IsSuccess)
                    return Result<OrganizationDto>.Failure(getResult.Error);

                if (getResult.Value == null)
                    return Result<OrganizationDto>.Failure("Organization not found");

                var organization = getResult.Value;

                // Check if name is available (exclude current organization)
                if (organization.Name != request.Name)
                {
                    var nameAvailableResult = await IsOrganizationNameAvailableAsync(request.Name, id, cancellationToken);
                    if (!nameAvailableResult.IsSuccess)
                        return Result<OrganizationDto>.Failure(nameAvailableResult.Error);

                    if (!nameAvailableResult.Value)
                        return Result<OrganizationDto>.Failure("Organization name is already taken");
                }

                // Process logo if temp ID is provided
                if (!string.IsNullOrEmpty(request.LogoTempId))
                {
                    // Validate temp image exists and is not expired
                    var validationResult = await _imageUploadService.ValidateTempImageAsync(request.LogoTempId, cancellationToken);
                    if (validationResult.IsFailure)
                    {
                        _logger.LogWarning("Invalid temp logo {TempId} for organization {OrganizationId}: {Error}", 
                            request.LogoTempId, id, validationResult.Error);
                        // Continue with update but keep old logo
                        request.LogoUrl = organization.LogoUrl;
                    }
                    else
                    {
                        // Move logo from temp to logo directory
                        var logoResult = await _imageUploadService.MoveToLogoAsync(request.LogoTempId, cancellationToken);
                        if (logoResult.IsSuccess)
                        {
                            // Delete old logo if it exists
                            if (!string.IsNullOrEmpty(organization.LogoUrl))
                            {
                                await _imageUploadService.DeleteLogoAsync(organization.LogoUrl, cancellationToken);
                            }
                            
                            // Update the logo URL with the permanent path
                            request.LogoUrl = logoResult.Value.ImageUrl;
                            _logger.LogInformation("Successfully processed logo for organization {OrganizationId}: {TempId} -> {LogoUrl}", 
                                id, request.LogoTempId, logoResult.Value.ImageUrl);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to process logo for organization {OrganizationId}: {Error}", id, logoResult.Error);
                            // Keep the old logo URL
                            request.LogoUrl = organization.LogoUrl;
                        }
                    }
                }

                // Update organization
                organization.UpdateFromDto(request, updatedBy);

                var updateResult = await _organizationRepository.UpdateAsync(organization, cancellationToken);
                if (!updateResult.IsSuccess)
                    return Result<OrganizationDto>.Failure(updateResult.Error);

                return Result<OrganizationDto>.Success(updateResult.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating organization {OrganizationId}", id);
                return Result<OrganizationDto>.Failure("Failed to update organization");
            }
        }

        public async Task<Result> DeleteAsync(Guid id, string deletedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _organizationRepository.DeleteAsync(id, deletedBy, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting organization {OrganizationId}", id);
                return Result.Failure("Failed to delete organization");
            }
        }

        // Organization search and pagination
        public async Task<Result<PaginatedDto<OrganizationDto>>> GetPaginatedAsync(
            int page,
            int limit,
            string? search = null,
            OrganizationStatus? status = null,
            string? city = null,
            string? country = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _organizationRepository.GetPaginatedAsync(
                    page, limit, search, status, city, country, sortBy, sortOrder, cancellationToken);

                if (!result.IsSuccess)
                    return Result<PaginatedDto<OrganizationDto>>.Failure(result.Error);

                var dtos = result.Value.Organizations.Select(o => o.ToDto());
                var paginatedResult = new PaginatedDto<OrganizationDto>
                {
                    Data = dtos,
                    TotalCount = result.Value.TotalCount,
                    PageNumber = page,
                    PageSize = limit,
                    TotalPages = (int)Math.Ceiling((double)result.Value.TotalCount / limit)
                };

                return Result<PaginatedDto<OrganizationDto>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting paginated organizations");
                return Result<PaginatedDto<OrganizationDto>>.Failure("Failed to retrieve organizations");
            }
        }

        // Organization member management
        public async Task<Result<IEnumerable<OrganizationMemberDto>>> GetMembersAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Authorization: Only organization members can view the member list
                var authResult = await _organizationRepository.CheckOrganizationMembershipAsync(_currentUserService, organizationId);
                if (!authResult.IsSuccess)
                    return Result<IEnumerable<OrganizationMemberDto>>.Failure(authResult.Error);

                var result = await _organizationRepository.GetMembersAsync(organizationId, cancellationToken);
                if (!result.IsSuccess)
                    return Result<IEnumerable<OrganizationMemberDto>>.Failure(result.Error);

                var dtos = result.Value.Select(m => m.ToDto());
                return Result<IEnumerable<OrganizationMemberDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization members {OrganizationId}", organizationId);
                return Result<IEnumerable<OrganizationMemberDto>>.Failure("Failed to retrieve organization members");
            }
        }

        public async Task<Result<OrganizationMemberDto>> GetMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _organizationRepository.GetMemberAsync(organizationId, userId, cancellationToken);
                if (!result.IsSuccess)
                    return Result<OrganizationMemberDto>.Failure(result.Error);

                if (result.Value == null)
                    return Result<OrganizationMemberDto>.Failure("Organization member not found");

                return Result<OrganizationMemberDto>.Success(result.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization member {OrganizationId}/{UserId}", organizationId, userId);
                return Result<OrganizationMemberDto>.Failure("Failed to retrieve organization member");
            }
        }

        public async Task<Result<OrganizationMemberDto>> AddMemberAsync(Guid organizationId, AddMemberRequest request, string addedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                // Authorization: Only organization admins/owners can add members
                var authResult = await _organizationRepository.CheckOrganizationAdminAsync(_currentUserService, organizationId);
                if (!authResult.IsSuccess)
                    return Result<OrganizationMemberDto>.Failure(authResult.Error);

                // Verify organization exists
                var orgExistsResult = await _organizationRepository.ExistsAsync(organizationId, cancellationToken);
                if (!orgExistsResult.IsSuccess)
                    return Result<OrganizationMemberDto>.Failure(orgExistsResult.Error);

                if (!orgExistsResult.Value)
                    return Result<OrganizationMemberDto>.Failure("Organization not found");

                // Verify user exists
                var userExists = await _userRepository.ExistsAsync(request.UserId, cancellationToken);
                if (!userExists)
                    return Result<OrganizationMemberDto>.Failure("User not found");

                // Check if user is already a member
                var existingMemberResult = await _organizationRepository.GetMemberAsync(organizationId, request.UserId, cancellationToken);
                if (existingMemberResult.IsSuccess && existingMemberResult.Value != null && !existingMemberResult.Value.IsDeleted)
                    return Result<OrganizationMemberDto>.Failure("User is already a member of this organization");

                // Create member entity
                var member = request.ToEntity(organizationId, addedBy);

                var result = await _organizationRepository.AddMemberAsync(member, cancellationToken);
                if (!result.IsSuccess)
                    return Result<OrganizationMemberDto>.Failure(result.Error);

                // Dispatch domain event
                var domainEvent = new OrganizationMemberAddedEvent(organizationId, request.UserId, request.Role, addedBy);
                await _eventDispatcher.DispatchAsync(domainEvent, cancellationToken);

                return Result<OrganizationMemberDto>.Success(result.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding member to organization {OrganizationId}", organizationId);
                return Result<OrganizationMemberDto>.Failure("Failed to add organization member");
            }
        }

        public async Task<Result<OrganizationMemberDto>> UpdateMemberRoleAsync(Guid organizationId, Guid userId, OrganizationMemberRole newRole, string updatedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                // Authorization: Only organization admins/owners can update member roles
                var authResult = await _organizationRepository.CheckOrganizationAdminAsync(_currentUserService, organizationId);
                if (!authResult.IsSuccess)
                    return Result<OrganizationMemberDto>.Failure(authResult.Error);

                // Get existing member
                var memberResult = await _organizationRepository.GetMemberAsync(organizationId, userId, cancellationToken);
                if (!memberResult.IsSuccess)
                    return Result<OrganizationMemberDto>.Failure(memberResult.Error);

                if (memberResult.Value == null)
                    return Result<OrganizationMemberDto>.Failure("Organization member not found");

                var member = memberResult.Value;

                // Prevent owner role changes
                if (member.Role == OrganizationMemberRole.Owner || newRole == OrganizationMemberRole.Owner)
                    return Result<OrganizationMemberDto>.Failure("Owner role cannot be changed through this method");

                // Update role
                member.UpdateRole(newRole, updatedBy);

                var updateResult = await _organizationRepository.UpdateMemberAsync(member, cancellationToken);
                if (!updateResult.IsSuccess)
                    return Result<OrganizationMemberDto>.Failure(updateResult.Error);

                return Result<OrganizationMemberDto>.Success(updateResult.Value.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating member role {OrganizationId}/{UserId}", organizationId, userId);
                return Result<OrganizationMemberDto>.Failure("Failed to update member role");
            }
        }

        public async Task<Result> RemoveMemberAsync(Guid organizationId, Guid userId, string removedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                // Authorization: Only organization admins/owners can remove members
                var authResult = await _organizationRepository.CheckOrganizationAdminAsync(_currentUserService, organizationId);
                if (!authResult.IsSuccess)
                    return Result.Failure(authResult.Error);

                // Check if user is owner (owners cannot be removed)
                var memberResult = await _organizationRepository.GetMemberAsync(organizationId, userId, cancellationToken);
                if (memberResult.IsSuccess && memberResult.Value?.Role == OrganizationMemberRole.Owner)
                    return Result.Failure("Organization owner cannot be removed");

                return await _organizationRepository.RemoveMemberAsync(organizationId, userId, removedBy, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing member from organization {OrganizationId}/{UserId}", organizationId, userId);
                return Result.Failure("Failed to remove organization member");
            }
        }

        public async Task<Result<IEnumerable<OrganizationDto>>> GetUserOrganizationsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _organizationRepository.GetUserOrganizationsAsync(userId, cancellationToken);
                if (!result.IsSuccess)
                    return Result<IEnumerable<OrganizationDto>>.Failure(result.Error);

                var dtos = result.Value.Select(o => o.ToDto());
                return Result<IEnumerable<OrganizationDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user organizations {UserId}", userId);
                return Result<IEnumerable<OrganizationDto>>.Failure("Failed to retrieve user organizations");
            }
        }

        // Organization statistics
        public async Task<Result<OrganizationStatisticsDto>> GetStatisticsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var totalResult = await _organizationRepository.GetTotalCountAsync(cancellationToken);
                var activeResult = await _organizationRepository.GetActiveCountAsync(cancellationToken);
                var pendingResult = await _organizationRepository.GetPendingCountAsync(cancellationToken);

                if (!totalResult.IsSuccess || !activeResult.IsSuccess || !pendingResult.IsSuccess)
                    return Result<OrganizationStatisticsDto>.Failure("Failed to retrieve organization statistics");

                // Get additional counts by status
                var suspendedResult = await GetByStatusAsync(OrganizationStatus.Suspended, cancellationToken);
                var inactiveResult = await GetByStatusAsync(OrganizationStatus.Inactive, cancellationToken);

                var statistics = new OrganizationStatisticsDto
                {
                    TotalOrganizations = totalResult.Value,
                    ActiveOrganizations = activeResult.Value,
                    PendingOrganizations = pendingResult.Value,
                    SuspendedOrganizations = suspendedResult.IsSuccess ? suspendedResult.Value.Count() : 0,
                    InactiveOrganizations = inactiveResult.IsSuccess ? inactiveResult.Value.Count() : 0,
                    TotalMembers = 0, // TODO: Implement member count aggregation
                    TotalAds = 0 // TODO: Implement ad count aggregation
                };

                return Result<OrganizationStatisticsDto>.Success(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization statistics");
                return Result<OrganizationStatisticsDto>.Failure("Failed to retrieve organization statistics");
            }
        }

        // Validation operations
        public async Task<Result<bool>> CanUserManageOrganizationAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _organizationRepository.UserCanManageAsync(organizationId, userId, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking organization management permissions {OrganizationId}/{UserId}", organizationId, userId);
                return Result<bool>.Failure("Failed to check organization management permissions");
            }
        }

        public async Task<Result<bool>> IsOrganizationNameAvailableAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var existsResult = await _organizationRepository.NameExistsAsync(name, excludeId, cancellationToken);
                if (!existsResult.IsSuccess)
                    return Result<bool>.Failure(existsResult.Error);

                return Result<bool>.Success(!existsResult.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking organization name availability {Name}", name);
                return Result<bool>.Failure("Failed to check organization name availability");
            }
        }

        public async Task<Result<bool>> IsUserMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _organizationRepository.UserIsMemberAsync(organizationId, userId, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking user membership {OrganizationId}/{UserId}", organizationId, userId);
                return Result<bool>.Failure("Failed to check user membership");
            }
        }
    }
}