using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Authorization.Extensions;
using Makitii.Application.Common.DTOs;
using Makitii.Application.Common.Events;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Ads.DTOs;
using Makitii.Application.Features.Ads.Mapping;
using Makitii.Application.Features.AnonymousTracking.Services;
using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;
using Makitii.Domain.Events;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Makitii.Application.Features.Ads.Services
{
    public class AdService : IAdService
    {
        private readonly IAdRepository _adRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICategoryPropertyRepository _categoryPropertyRepository;
        private readonly IUserRepository _userRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IImageUploadService _imageUploadService;
        private readonly IAnonymousSessionService _anonymousSessionService;
        private readonly IAnonymousActivityService _anonymousActivityService;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<AdService> _logger;

        public AdService(
            IAdRepository adRepository,
            ICategoryRepository categoryRepository,
            ICategoryPropertyRepository categoryPropertyRepository,
            IUserRepository userRepository,
            IOrganizationRepository organizationRepository,
            IImageUploadService imageUploadService,
            IAnonymousSessionService anonymousSessionService,
            IAnonymousActivityService anonymousActivityService,
            IDomainEventDispatcher domainEventDispatcher,
            ICurrentUserService currentUserService,
            ILogger<AdService> logger)
        {
            _adRepository = adRepository;
            _categoryRepository = categoryRepository;
            _categoryPropertyRepository = categoryPropertyRepository;
            _userRepository = userRepository;
            _organizationRepository = organizationRepository;
            _imageUploadService = imageUploadService;
            _anonymousSessionService = anonymousSessionService;
            _anonymousActivityService = anonymousActivityService;
            _domainEventDispatcher = domainEventDispatcher;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        public async Task<Result<PaginatedDto<AdDto>>> GetAdsAsync(
            string? query = null,
            Guid? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? city = null,
            string? country = null,
            int page = 1,
            int limit = 12,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Get paginated ads with filters
                var ads = await _adRepository.GetPaginatedAsync(
                    query, categoryId, minPrice, maxPrice, city, country,
                    page, limit, sortBy, sortOrder, cancellationToken);

                var adDtos = ads.Data.Select(ad => ad.ToDto()).ToList();

                var result = new PaginatedDto<AdDto>
                {
                    Data = adDtos,
                    TotalCount = ads.TotalCount,
                    PageNumber = ads.PageNumber,
                    PageSize = ads.PageSize,
                    TotalPages = ads.TotalPages
                };

                return Result<PaginatedDto<AdDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ads with filters");
                return Result<PaginatedDto<AdDto>>.Failure("An error occurred while retrieving ads");
            }
        }

        public async Task<Result<AdDto>> CreateAdAsync(CreateAdRequest request, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Verify user exists and is active
                var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
                if (user == null || !user.IsActive)
                {
                    return Result<AdDto>.Failure("User not found or inactive");
                }

                // If OrganizationId is specified, validate organization membership
                if (request.OrganizationId.HasValue)
                {
                    var authResult = await _organizationRepository.CheckOrganizationMembershipAsync(_currentUserService, request.OrganizationId.Value);
                    if (!authResult.IsSuccess)
                        return Result<AdDto>.Failure($"Organization access denied: {authResult.Error}");

                    // Verify organization exists and is active
                    var orgResult = await _organizationRepository.GetByIdAsync(request.OrganizationId.Value, cancellationToken);
                    if (!orgResult.IsSuccess || orgResult.Value == null)
                        return Result<AdDto>.Failure("Organization not found");

                    if (orgResult.Value.Status != OrganizationStatus.Active)
                        return Result<AdDto>.Failure("Organization is not active");
                }

                // Verify category exists and is active
                var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
                if (category == null || !category.IsActive)
                {
                    return Result<AdDto>.Failure("Category not found or inactive");
                }

                // Validate ad properties against category properties
                var propertyValidationResult = await ValidateAdPropertiesAsync(request.Properties, request.CategoryId, cancellationToken);
                if (propertyValidationResult.IsFailure)
                {
                    return Result<AdDto>.Failure(propertyValidationResult.Error ?? "Property validation failed");
                }

                // Create the ad entity
                var ad = request.ToEntity(user.Id, AdStatus.Draft);

                // Create ad properties
                foreach (var propertyRequest in request.Properties)
                {
                    var adProperty = propertyRequest.ToEntity(ad.Id);
                    ad.Properties.Add(adProperty);
                }

                // Validate and process image metadata
                foreach (var imageRequest in request.Images)
                {
                    // Validate temp image exists and is not expired
                    var validationResult = await _imageUploadService.ValidateTempImageAsync(imageRequest.TempId, cancellationToken);
                    if (validationResult.IsFailure)
                    {
                        _logger.LogWarning("Invalid temp image {TempId}: {Error}", imageRequest.TempId, validationResult.Error);
                        continue;
                    }

                    // Move image from temp to permanent storage
                    var moveResult = await _imageUploadService.MoveImageToPermanentAsync(imageRequest.TempId, cancellationToken);
                    if (moveResult.IsSuccess)
                    {
                        var uploadedImage = moveResult.Value;
                        var adImage = imageRequest.ToEntity(ad.Id, uploadedImage.ImageUrl, uploadedImage.ThumbnailUrl);
                        
                        // Update dimensions if available
                        if (uploadedImage.Width.HasValue)
                        {
                            adImage.Width = uploadedImage.Width;
                        }
                        if (uploadedImage.Height.HasValue)
                        {
                            adImage.Height = uploadedImage.Height;
                        }

                        ad.Images.Add(adImage);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to move temp image {TempId} to permanent storage: {Error}", imageRequest.TempId, moveResult.Error);
                    }
                }

                // Ensure at least one image is marked as primary if there are images
                if (ad.Images.Any() && !ad.Images.Any(i => i.IsPrimary))
                {
                    ad.Images.OrderBy(i => i.DisplayOrder).First().IsPrimary = true;
                }

                // Save the ad
                var createdAd = await _adRepository.CreateAsync(ad, cancellationToken);

                // Load full details for response
                var adWithDetails = await _adRepository.GetByIdWithDetailsAsync(createdAd.Id, cancellationToken);
                
                _logger.LogInformation("Ad created successfully: {AdId} by user {UserId}", createdAd.Id, userId);

                return Result<AdDto>.Success(adWithDetails!.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ad for user: {UserId}", userId);
                return Result<AdDto>.Failure("An error occurred while creating the ad");
            }
        }

        public async Task<Result<AdDto>> CreateOrganizationAdAsync(CreateAdRequest request, Guid organizationId, Guid adminUserId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Verify organization exists and is active
                var orgResult = await _organizationRepository.GetByIdAsync(organizationId, cancellationToken);
                if (!orgResult.IsSuccess || orgResult.Value == null)
                    return Result<AdDto>.Failure("Organization not found");

                if (orgResult.Value.Status != OrganizationStatus.Active)
                    return Result<AdDto>.Failure("Organization is not active");

                var organization = orgResult.Value;

                // For organization ads, populate contact details from organization if not provided
                if (string.IsNullOrWhiteSpace(request.ContactPhone))
                    request.ContactPhone = organization.ContactPhone;
                
                if (string.IsNullOrWhiteSpace(request.ContactEmail))
                    request.ContactEmail = organization.ContactEmail;

                if (string.IsNullOrWhiteSpace(request.City))
                    request.City = organization.City;

                if (string.IsNullOrWhiteSpace(request.Country))
                    request.Country = organization.Country;

                // Set the organization ID
                request.OrganizationId = organizationId;

                // Verify category exists and is active
                var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
                if (category == null || !category.IsActive)
                {
                    return Result<AdDto>.Failure("Category not found or inactive");
                }

                // Validate ad properties against category properties
                var propertyValidationResult = await ValidateAdPropertiesAsync(request.Properties, request.CategoryId, cancellationToken);
                if (propertyValidationResult.IsFailure)
                {
                    return Result<AdDto>.Failure(propertyValidationResult.Error ?? "Property validation failed");
                }

                // Create the ad entity (using adminUserId as creator, but it will be an organization ad)
                var ad = request.ToEntity(adminUserId, AdStatus.Approved);

                // Create ad properties
                foreach (var propertyRequest in request.Properties)
                {
                    var adProperty = propertyRequest.ToEntity(ad.Id);
                    ad.Properties.Add(adProperty);
                }

                // Process images if any
                if (request.Images.Any())
                {
                    foreach (var imageRequest in request.Images)
                    {
                        var validationResult = await _imageUploadService.ValidateTempImageAsync(imageRequest.TempId, cancellationToken);
                        if (validationResult.IsFailure)
                        {
                            _logger.LogWarning("Invalid image temp ID {TempId}: {Error}", imageRequest.TempId, validationResult.Error);
                            continue;
                        }

                        var imageResult = await _imageUploadService.MoveImageToPermanentAsync(imageRequest.TempId, cancellationToken);
                        if (imageResult.IsSuccess)
                        {
                            var adImage = imageRequest.ToEntity(ad.Id, imageResult.Value.ImageUrl, imageResult.Value.ThumbnailUrl);
                            ad.Images.Add(adImage);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to process image {TempId}: {Error}", imageRequest.TempId, imageResult.Error);
                        }
                    }
                }

                // Ensure we have at least one primary image
                if (ad.Images.Any() && !ad.Images.Any(i => i.IsPrimary))
                {
                    ad.Images.OrderBy(i => i.DisplayOrder).First().IsPrimary = true;
                }

                // Save the ad
                var createdAd = await _adRepository.CreateAsync(ad, cancellationToken);

                // Load full details for response
                var adWithDetails = await _adRepository.GetByIdWithDetailsAsync(createdAd.Id, cancellationToken);

                _logger.LogInformation("Organization ad created successfully: {AdId} for organization {OrganizationId} by admin {AdminId}", 
                    createdAd.Id, organizationId, adminUserId);
                
                return Result<AdDto>.Success(adWithDetails!.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating organization ad for organization: {OrganizationId} by admin: {AdminId}", 
                    organizationId, adminUserId);
                return Result<AdDto>.Failure("An error occurred while creating the organization ad");
            }
        }

        public async Task<Result<AdDto>> GetAdByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var ad = await _adRepository.GetByIdWithDetailsAsync(id, cancellationToken);
                if (ad == null)
                {
                    return Result<AdDto>.Failure("Ad not found");
                }

                return Result<AdDto>.Success(ad.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ad: {AdId}", id);
                return Result<AdDto>.Failure("An error occurred while retrieving the ad");
            }
        }

        public async Task<Result<AdDto>> GetAdBySlugAsync(string slug, CancellationToken cancellationToken = default)
        {
            try
            {
                var ad = await _adRepository.GetBySlugAsync(slug, cancellationToken);
                if (ad == null)
                {
                    return Result<AdDto>.Failure("Ad not found");
                }

                return Result<AdDto>.Success(ad.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ad by slug: {Slug}", slug);
                return Result<AdDto>.Failure("An error occurred while retrieving the ad");
            }
        }

        public async Task<Result<AdDto>> UpdateAdAsync(Guid id, UpdateAdRequest request, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var ad = await _adRepository.GetByIdWithDetailsAsync(id, cancellationToken);
                if (ad == null)
                {
                    return Result<AdDto>.Failure("Ad not found");
                }

                if (ad.UserId != userId)
                {
                    return Result<AdDto>.Failure("You can only update your own ads");
                }

                if (ad.Status == AdStatus.Approved || ad.Status == AdStatus.Sold)
                {
                    return Result<AdDto>.Failure("Cannot update approved or sold ads");
                }

                // Validate ad properties against category properties
                var propertyValidationResult = await ValidateAdPropertiesAsync(request.Properties, ad.CategoryId, cancellationToken);
                if (propertyValidationResult.IsFailure)
                {
                    return Result<AdDto>.Failure(propertyValidationResult.Error ?? "Property validation failed");
                }

                // Update ad basic information
                ad.UpdateFromRequest(request);

                // Clear existing properties and add new ones
                ad.Properties.Clear();
                foreach (var propertyRequest in request.Properties)
                {
                    var adProperty = propertyRequest.ToEntity(ad.Id);
                    ad.Properties.Add(adProperty);
                }

                // Handle image updates - delete old images first
                var oldImages = ad.Images.ToList();
                foreach (var oldImage in oldImages)
                {
                    await _imageUploadService.DeletePermanentImageAsync(oldImage.ImageUrl, cancellationToken);
                }
                ad.Images.Clear();

                // Validate and process image metadata for updates
                foreach (var imageRequest in request.Images)
                {
                    // Validate temp image exists and is not expired
                    var validationResult = await _imageUploadService.ValidateTempImageAsync(imageRequest.TempId, cancellationToken);
                    if (validationResult.IsFailure)
                    {
                        _logger.LogWarning("Invalid temp image {TempId}: {Error}", imageRequest.TempId, validationResult.Error);
                        continue;
                    }

                    // Move image from temp to permanent storage
                    var moveResult = await _imageUploadService.MoveImageToPermanentAsync(imageRequest.TempId, cancellationToken);
                    if (moveResult.IsSuccess)
                    {
                        var uploadedImage = moveResult.Value;
                        var adImage = imageRequest.ToEntity(ad.Id, uploadedImage.ImageUrl, uploadedImage.ThumbnailUrl);
                        
                        // Update dimensions if available
                        if (uploadedImage.Width.HasValue)
                        {
                            adImage.Width = uploadedImage.Width;
                        }
                        if (uploadedImage.Height.HasValue)
                        {
                            adImage.Height = uploadedImage.Height;
                        }

                        ad.Images.Add(adImage);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to move temp image {TempId} to permanent storage: {Error}", imageRequest.TempId, moveResult.Error);
                    }
                }

                // Ensure at least one image is marked as primary if there are images
                if (ad.Images.Any() && !ad.Images.Any(i => i.IsPrimary))
                {
                    ad.Images.OrderBy(i => i.DisplayOrder).First().IsPrimary = true;
                }

                var updatedAd = await _adRepository.UpdateAsync(ad, cancellationToken);

                _logger.LogInformation("Ad updated successfully: {AdId} by user {UserId}", id, userId);

                return Result<AdDto>.Success(updatedAd.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ad: {AdId} by user: {UserId}", id, userId);
                return Result<AdDto>.Failure("An error occurred while updating the ad");
            }
        }

        public async Task<Result> DeleteAdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userOwnsAd = await _adRepository.UserOwnsAdAsync(id, userId, cancellationToken);
                if (!userOwnsAd)
                {
                    return Result.Failure("Ad not found or you don't have permission to delete it");
                }

                await _adRepository.DeleteAsync(id, cancellationToken);

                _logger.LogInformation("Ad deleted successfully: {AdId} by user {UserId}", id, userId);

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting ad: {AdId} by user: {UserId}", id, userId);
                return Result.Failure("An error occurred while deleting the ad");
            }
        }

        public async Task<Result<IEnumerable<AdDto>>> GetUserAdsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var ads = await _adRepository.GetByUserIdAsync(userId, cancellationToken);
                var adDtos = ads.Select(a => a.ToDto()).ToList();

                return Result<IEnumerable<AdDto>>.Success(adDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ads for user: {UserId}", userId);
                return Result<IEnumerable<AdDto>>.Failure("An error occurred while retrieving user ads");
            }
        }

        public async Task<Result<IEnumerable<AdDto>>> GetAdsByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default)
        {
            try
            {
                var ads = await _adRepository.GetByCategoryIdAsync(categoryId, cancellationToken);
                var adDtos = ads.Select(a => a.ToDto()).ToList();

                return Result<IEnumerable<AdDto>>.Success(adDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ads for category: {CategoryId}", categoryId);
                return Result<IEnumerable<AdDto>>.Failure("An error occurred while retrieving category ads");
            }
        }

        public async Task<Result<AdDto>> PublishAdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var ad = await _adRepository.GetByIdWithDetailsAsync(id, cancellationToken);
                if (ad == null)
                {
                    return Result<AdDto>.Failure("Ad not found");
                }

                if (ad.UserId != userId)
                {
                    return Result<AdDto>.Failure("You can only publish your own ads");
                }

                if (ad.Status != AdStatus.Draft)
                {
                    return Result<AdDto>.Failure("Only draft ads can be published");
                }

                ad.Status = AdStatus.PendingApproval;
                ad.PublishedAt = DateTime.UtcNow;

                var updatedAd = await _adRepository.UpdateAsync(ad, cancellationToken);

                _logger.LogInformation("Ad published successfully: {AdId} by user {UserId}", id, userId);

                return Result<AdDto>.Success(updatedAd.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing ad: {AdId} by user: {UserId}", id, userId);
                return Result<AdDto>.Failure("An error occurred while publishing the ad");
            }
        }

        public async Task<Result> IncrementViewCountAsync(Guid id, string? ipAddress = null, CancellationToken cancellationToken = default)
        {
            try
            {
                // Get minimal ad info for validation and event data
                var ad = await _adRepository.GetByIdAsync(id, cancellationToken);
                if (ad == null)
                {
                    return Result.Failure("Ad not found");
                }

                // Only track views for active (approved) ads
                if (!ad.IsActive)
                {
                    _logger.LogDebug("Skipping view tracking for inactive ad: {AdId}", id);
                    return Result.Success(); // Don't fail, just don't track
                }

                // Get current user context for proper deduplication
                var userId = await _currentUserService.GetApplicationUserIdAsync();

                // Create and dispatch the event with user context and IP for deduplication
                var adViewedEvent = new AdViewedEvent(
                    adId: ad.Id,
                    categoryId: ad.CategoryId,
                    userId: userId, // For authenticated users
                    ipAddress: ipAddress // For anonymous user deduplication
                );

                await _domainEventDispatcher.DispatchAsync(adViewedEvent, cancellationToken);

                _logger.LogDebug("Published AdViewedEvent for ad: {AdId} with user: {UserId}", 
                    id, userId?.ToString() ?? "anonymous");
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing view event for ad: {AdId}", id);
                return Result.Failure("An error occurred while tracking view");
            }
        }

        public async Task<Result> TrackAdViewAsync(Guid id, TrackAdViewRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Get minimal ad info for validation and event data
                var ad = await _adRepository.GetByIdAsync(id, cancellationToken);
                if (ad == null)
                {
                    return Result.Failure("Ad not found");
                }

                // Only track views for active (approved) ads
                if (!ad.IsActive)
                {
                    _logger.LogDebug("Skipping view tracking for inactive ad: {AdId}", id);
                    return Result.Success(); // Don't fail, just don't track
                }

                // Create and dispatch the event with all tracking data
                var adViewedEvent = new AdViewedEvent(
                    adId: ad.Id,
                    categoryId: ad.CategoryId,
                    userId: null, // Anonymous view
                    sessionToken: request.SessionToken,
                    ipAddress: request.IpAddress,
                    userAgent: request.UserAgent,
                    country: request.Country,
                    city: request.City,
                    region: request.Region,
                    referrerUrl: request.ReferrerUrl,
                    pageUrl: request.PageUrl,
                    dwellTimeSeconds: request.DwellTimeSeconds
                );

                await _domainEventDispatcher.DispatchAsync(adViewedEvent, cancellationToken);

                _logger.LogDebug("Published detailed AdViewedEvent for ad: {AdId} with session: {SessionToken}", 
                    id, request.SessionToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing detailed view event for ad: {AdId}", id);
                return Result.Failure("An error occurred while tracking ad view");
            }
        }

        private async Task<Result> ValidateAdPropertiesAsync(List<AdPropertyRequest> properties, Guid categoryId, CancellationToken cancellationToken)
        {
            try
            {
                // Get all category properties for this category
                var categoryProperties = await _categoryPropertyRepository.GetByCategoryIdAsync(categoryId);
                var activeProperties = categoryProperties.Where(cp => cp.IsActive).ToList();

                // Check for required properties
                foreach (var categoryProperty in activeProperties.Where(cp => cp.IsRequired))
                {
                    var adProperty = properties.FirstOrDefault(p => p.CategoryPropertyId == categoryProperty.Id);
                    if (adProperty == null || string.IsNullOrWhiteSpace(adProperty.Value))
                    {
                        return Result.Failure($"Property '{categoryProperty.DisplayName}' is required");
                    }
                }

                // Validate each provided property
                foreach (var propertyRequest in properties)
                {
                    var categoryProperty = activeProperties.FirstOrDefault(cp => cp.Id == propertyRequest.CategoryPropertyId);
                    if (categoryProperty == null)
                    {
                        return Result.Failure($"Invalid property provided");
                    }

                    var validationResult = ValidatePropertyValue(propertyRequest.Value, categoryProperty);
                    if (validationResult.IsFailure)
                    {
                        return Result.Failure($"Property '{categoryProperty.DisplayName}': {validationResult.Error}");
                    }
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating ad properties for category: {CategoryId}", categoryId);
                return Result.Failure("An error occurred while validating properties");
            }
        }

        private static Result ValidatePropertyValue(string value, CategoryProperty categoryProperty)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return categoryProperty.IsRequired 
                    ? Result.Failure("Value is required") 
                    : Result.Success();
            }

            return categoryProperty.PropertyType switch
            {
                CategoryPropertyType.Text => ValidateTextProperty(value, categoryProperty),
                CategoryPropertyType.Number => ValidateNumberProperty(value, categoryProperty),
                CategoryPropertyType.Boolean => ValidateBooleanProperty(value),
                CategoryPropertyType.Date => ValidateDateProperty(value),
                CategoryPropertyType.Dropdown => ValidateDropdownProperty(value, categoryProperty),
                CategoryPropertyType.MultiSelect => ValidateMultiSelectProperty(value, categoryProperty),
                CategoryPropertyType.Currency => ValidateCurrencyProperty(value, categoryProperty),
                CategoryPropertyType.Email => ValidateEmailProperty(value),
                CategoryPropertyType.Phone => ValidatePhoneProperty(value),
                CategoryPropertyType.Url => ValidateUrlProperty(value),
                CategoryPropertyType.Range => ValidateRangeProperty(value, categoryProperty),
                CategoryPropertyType.Checkbox => ValidateCheckboxProperty(value, categoryProperty),
                CategoryPropertyType.Radio => ValidateRadioProperty(value, categoryProperty),
                _ => Result.Success()
            };
        }

        private static Result ValidateTextProperty(string value, CategoryProperty property)
        {
            if (property.MinLength.HasValue && value.Length < property.MinLength.Value)
                return Result.Failure($"Minimum length is {property.MinLength.Value} characters");

            if (property.MaxLength.HasValue && value.Length > property.MaxLength.Value)
                return Result.Failure($"Maximum length is {property.MaxLength.Value} characters");

            return Result.Success();
        }

        private static Result ValidateNumberProperty(string value, CategoryProperty property)
        {
            if (!decimal.TryParse(value, out decimal numValue))
                return Result.Failure("Must be a valid number");

            if (property.MinValue.HasValue && numValue < property.MinValue.Value)
                return Result.Failure($"Minimum value is {property.MinValue.Value}");

            if (property.MaxValue.HasValue && numValue > property.MaxValue.Value)
                return Result.Failure($"Maximum value is {property.MaxValue.Value}");

            return Result.Success();
        }

        private static Result ValidateBooleanProperty(string value)
        {
            if (!bool.TryParse(value, out _))
                return Result.Failure("Must be true or false");

            return Result.Success();
        }

        private static Result ValidateDateProperty(string value)
        {
            if (!DateTime.TryParse(value, out _))
                return Result.Failure("Must be a valid date");

            return Result.Success();
        }

        private static Result ValidateDropdownProperty(string value, CategoryProperty property)
        {
            var options = property.GetOptionsAsList();
            if (options.Count == 0)
                return Result.Success(); // No validation if no options configured

            if (!options.Contains(value, StringComparer.OrdinalIgnoreCase))
                return Result.Failure($"Must be one of: {string.Join(", ", options)}");

            return Result.Success();
        }

        private static Result ValidateMultiSelectProperty(string value, CategoryProperty property)
        {
            var options = property.GetOptionsAsList();
            if (options.Count == 0)
                return Result.Success(); // No validation if no options configured

            var selectedValues = value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(v => v.Trim())
                                     .ToList();

            foreach (var selectedValue in selectedValues)
            {
                if (!options.Contains(selectedValue, StringComparer.OrdinalIgnoreCase))
                    return Result.Failure($"'{selectedValue}' is not a valid option. Must be one of: {string.Join(", ", options)}");
            }

            return Result.Success();
        }

        private static Result ValidateCurrencyProperty(string value, CategoryProperty property)
        {
            if (!decimal.TryParse(value, out decimal numValue))
                return Result.Failure("Must be a valid currency amount");

            if (numValue < 0)
                return Result.Failure("Currency amount cannot be negative");

            if (property.MinValue.HasValue && numValue < property.MinValue.Value)
                return Result.Failure($"Minimum amount is {property.MinValue.Value}");

            if (property.MaxValue.HasValue && numValue > property.MaxValue.Value)
                return Result.Failure($"Maximum amount is {property.MaxValue.Value}");

            return Result.Success();
        }

        private static Result ValidateEmailProperty(string value)
        {
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
            if (!emailRegex.IsMatch(value))
                return Result.Failure("Must be a valid email address");

            return Result.Success();
        }

        private static Result ValidatePhoneProperty(string value)
        {
            var phoneRegex = new Regex(@"^\+?[1-9]\d{1,14}$");
            if (!phoneRegex.IsMatch(value))
                return Result.Failure("Must be a valid phone number");

            return Result.Success();
        }

        private static Result ValidateUrlProperty(string value)
        {
            if (!Uri.TryCreate(value, UriKind.Absolute, out Uri? uri) || 
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                return Result.Failure("Must be a valid URL");

            return Result.Success();
        }

        private static Result ValidateRangeProperty(string value, CategoryProperty property)
        {
            // Expect format like "min-max" or single number
            var parts = value.Split('-');
            if (parts.Length == 1)
            {
                // Single value
                return ValidateNumberProperty(value, property);
            }
            else if (parts.Length == 2)
            {
                // Range values
                if (!decimal.TryParse(parts[0].Trim(), out decimal minVal) ||
                    !decimal.TryParse(parts[1].Trim(), out decimal maxVal))
                    return Result.Failure("Range must be in format 'min-max' with valid numbers");

                if (minVal > maxVal)
                    return Result.Failure("Range minimum cannot be greater than maximum");

                return Result.Success();
            }

            return Result.Failure("Range must be a single number or in format 'min-max'");
        }

        private static Result ValidateCheckboxProperty(string value, CategoryProperty property)
        {
            var options = property.GetOptionsAsList();
            if (options.Count == 0)
                return Result.Success(); // No validation if no options configured

            var selectedValues = value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(v => v.Trim())
                                     .ToList();

            foreach (var selectedValue in selectedValues)
            {
                if (!options.Contains(selectedValue, StringComparer.OrdinalIgnoreCase))
                    return Result.Failure($"'{selectedValue}' is not a valid option. Must be one of: {string.Join(", ", options)}");
            }

            return Result.Success();
        }

        private static Result ValidateRadioProperty(string value, CategoryProperty property)
        {
            return ValidateDropdownProperty(value, property);
        }

        public async Task<Result<PaginatedDto<AdDto>>> GetOrganizationAdsAsync(Guid organizationId, int page = 1, int limit = 12, CancellationToken cancellationToken = default)
        {
            try
            {
                // First verify that the organization exists
                var organizationResult = await _organizationRepository.GetByIdAsync(organizationId, cancellationToken);
                if (organizationResult.IsFailure)
                {
                    return Result<PaginatedDto<AdDto>>.Failure("Organization not found");
                }

                if (organizationResult.Value == null)
                {
                    return Result<PaginatedDto<AdDto>>.Failure("Organization not found");
                }

                // Get ads for the organization
                var adsResult = await _adRepository.GetByOrganizationIdAsync(organizationId, page, limit, cancellationToken);
                
                var ads = adsResult.Ads.Select(ad => ad.ToDto()).ToList();

                var paginatedResult = new PaginatedDto<AdDto>
                {
                    Data = ads,
                    TotalCount = adsResult.TotalCount,
                    PageNumber = page,
                    PageSize = limit,
                    TotalPages = (int)Math.Ceiling((double)adsResult.TotalCount / limit)
                };

                return Result<PaginatedDto<AdDto>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ads for organization {OrganizationId}", organizationId);
                return Result<PaginatedDto<AdDto>>.Failure("Failed to retrieve organization ads");
            }
        }
    }
}