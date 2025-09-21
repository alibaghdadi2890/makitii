using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Application.Features.Users.Mapping;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;

namespace Makitii.Application.Features.Users.Services
{
    public class UserRegistrationService : IUserRegistrationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IKeycloakAdminService _keycloakAdminService;
        private readonly ITransactionService _transactionService;
        private readonly ILogger<UserRegistrationService> _logger;

        public UserRegistrationService(
            IUserRepository userRepository,
            IKeycloakAdminService keycloakAdminService,
            ITransactionService transactionService,
            ILogger<UserRegistrationService> logger)
        {
            _userRepository = userRepository;
            _keycloakAdminService = keycloakAdminService;
            _transactionService = transactionService;
            _logger = logger;
        }

        public async Task<Result<UserProfileDto>> RegisterUserWithTransactionAsync(RegisterUserRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Pre-validation outside transaction
                var emailExists = await _userRepository.EmailExistsAsync(request.Email, cancellationToken: cancellationToken);
                if (emailExists)
                {
                    return Result<UserProfileDto>.Failure("A user with this email already exists");
                }

                string? keycloakUserId = null;
                User? createdUser = null;

                // Execute the entire registration process with proper rollback handling
                try
                {
                    return await _transactionService.ExecuteInTransactionAsync(async () =>
                    {
                        _logger.LogInformation("Starting user registration for email: {Email}", request.Email);

                        // Step 1: Create user in database first to get application user ID
                        var user = request.ToEntity();
                        createdUser = await _userRepository.CreateAsync(user, cancellationToken);
                        
                        _logger.LogDebug("Database user created with ID: {UserId}", createdUser.Id);

                        // Step 2: Create user in Keycloak with application_user_id attribute
                        var attributes = new Dictionary<string, string>
                        {
                            ["application_user_id"] = createdUser.Id.ToString()
                        };

                        var keycloakResult = await _keycloakAdminService.CreateUserAsync(
                            request.Email,
                            request.Password,
                            request.FirstName,
                            request.LastName,
                            attributes,
                            cancellationToken);

                        if (keycloakResult.IsFailure)
                        {
                            _logger.LogError("Failed to create user in Keycloak: {Error}", keycloakResult.Error);
                            // Transaction will be automatically rolled back, database user will be deleted
                            throw new InvalidOperationException($"Failed to create user in Keycloak: {keycloakResult.Error}");
                        }

                        keycloakUserId = keycloakResult.Value;

                        // Step 3: Update local user with Keycloak ID
                        createdUser.KeycloakId = keycloakUserId;
                        var finalUser = await _userRepository.UpdateAsync(createdUser, cancellationToken);

                        _logger.LogInformation("User registered successfully: {UserId} - {Email} - KeycloakId: {KeycloakId}", 
                            finalUser.Id, finalUser.Email, finalUser.KeycloakId);

                        return Result<UserProfileDto>.Success(finalUser.ToDto());

                    }, cancellationToken);
                }
                catch (Exception ex)
                {
                    // Handle compensating transaction: cleanup Keycloak user if it was created but database transaction failed
                    if (keycloakUserId != null && createdUser != null)
                    {
                        _logger.LogWarning("Database transaction failed after Keycloak user creation. Attempting Keycloak cleanup for user: {KeycloakId}", keycloakUserId);
                        
                        try
                        {
                            await _keycloakAdminService.DeleteUserAsync(keycloakUserId, cancellationToken);
                            _logger.LogInformation("Successfully cleaned up Keycloak user: {KeycloakId}", keycloakUserId);
                        }
                        catch (Exception cleanupEx)
                        {
                            _logger.LogError(cleanupEx, "Failed to cleanup Keycloak user {KeycloakId} after database transaction failure", keycloakUserId);
                            // Don't throw - the original database transaction failure is more important
                        }
                    }
                    
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration for email: {Email}", request.Email);
                return Result<UserProfileDto>.Failure("An error occurred during registration");
            }
        }

        public async Task<Result<UserProfileDto>> RegisterUserWithPhoneWithTransactionAsync(RegisterUserWithPhoneRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Pre-validation outside transaction
                var phoneExists = await _userRepository.PhoneNumberExistsAsync(request.PhoneNumber, cancellationToken: cancellationToken);
                if (phoneExists)
                {
                    return Result<UserProfileDto>.Failure("A user with this phone number already exists");
                }

                // Check email if provided
                if (!string.IsNullOrWhiteSpace(request.Email))
                {
                    var emailExists = await _userRepository.EmailExistsAsync(request.Email, cancellationToken: cancellationToken);
                    if (emailExists)
                    {
                        return Result<UserProfileDto>.Failure("A user with this email already exists");
                    }
                }

                string? keycloakUserId = null;
                User? createdUser = null;

                // Execute the entire registration process with proper rollback handling
                try
                {
                    return await _transactionService.ExecuteInTransactionAsync(async () =>
                    {
                        _logger.LogInformation("Starting user registration for phone: {PhoneNumber}", request.PhoneNumber);

                        // Step 1: Create user in database first to get application user ID
                        var user = request.ToEntity();
                        
                        // Set email to empty string if not provided since it's required in domain
                        if (string.IsNullOrWhiteSpace(user.Email))
                        {
                            user.Email = $"user_{Guid.NewGuid():N}@temp.makitii.com"; // Temporary email format
                        }

                        createdUser = await _userRepository.CreateAsync(user, cancellationToken);
                        
                        _logger.LogDebug("Database user created with ID: {UserId}", createdUser.Id);

                        // Step 2: Create user in Keycloak with application_user_id attribute
                        var attributes = new Dictionary<string, string>
                        {
                            ["application_user_id"] = createdUser.Id.ToString()
                        };

                        var keycloakResult = await _keycloakAdminService.CreateUserWithPhoneAsync(
                            request.PhoneNumber,
                            request.Password,
                            request.FirstName,
                            request.LastName,
                            request.Email,
                            attributes,
                            cancellationToken);

                        if (keycloakResult.IsFailure)
                        {
                            _logger.LogError("Failed to create user in Keycloak: {Error}", keycloakResult.Error);
                            // Transaction will be automatically rolled back, database user will be deleted
                            throw new InvalidOperationException($"Failed to create user in Keycloak: {keycloakResult.Error}");
                        }

                        keycloakUserId = keycloakResult.Value;

                        // Step 3: Update local user with Keycloak ID
                        createdUser.KeycloakId = keycloakUserId;
                        var finalUser = await _userRepository.UpdateAsync(createdUser, cancellationToken);

                        _logger.LogInformation("User registered with phone successfully: {UserId} - {PhoneNumber} - KeycloakId: {KeycloakId}", 
                            finalUser.Id, finalUser.PhoneNumber, finalUser.KeycloakId);

                        return Result<UserProfileDto>.Success(finalUser.ToDto());

                    }, cancellationToken);
                }
                catch (Exception ex)
                {
                    // Handle compensating transaction: cleanup Keycloak user if it was created but database transaction failed
                    if (keycloakUserId != null && createdUser != null)
                    {
                        _logger.LogWarning("Database transaction failed after Keycloak user creation. Attempting Keycloak cleanup for user: {KeycloakId}", keycloakUserId);
                        
                        try
                        {
                            await _keycloakAdminService.DeleteUserAsync(keycloakUserId, cancellationToken);
                            _logger.LogInformation("Successfully cleaned up Keycloak user: {KeycloakId}", keycloakUserId);
                        }
                        catch (Exception cleanupEx)
                        {
                            _logger.LogError(cleanupEx, "Failed to cleanup Keycloak user {KeycloakId} after database transaction failure", keycloakUserId);
                            // Don't throw - the original database transaction failure is more important
                        }
                    }
                    
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration for phone: {PhoneNumber}", request.PhoneNumber);
                return Result<UserProfileDto>.Failure("An error occurred during registration");
            }
        }
    }
}