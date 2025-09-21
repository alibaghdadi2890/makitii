using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Application.Features.Users.Mapping;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;

namespace Makitii.Application.Features.Users.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IKeycloakAdminService _keycloakAdminService;
        private readonly IUserRegistrationService _userRegistrationService;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IUserRepository userRepository,
            IKeycloakAdminService keycloakAdminService,
            IUserRegistrationService userRegistrationService,
            ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _keycloakAdminService = keycloakAdminService;
            _userRegistrationService = userRegistrationService;
            _logger = logger;
        }

        public async Task<Result<UserProfileDto>> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default)
        {
            return await _userRegistrationService.RegisterUserWithTransactionAsync(request, cancellationToken);
        }

        public async Task<Result<UserProfileDto>> RegisterWithPhoneAsync(RegisterUserWithPhoneRequest request, CancellationToken cancellationToken = default)
        {
            return await _userRegistrationService.RegisterUserWithPhoneWithTransactionAsync(request, cancellationToken);
        }

        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var tokenResult = await _keycloakAdminService.AuthenticateUserAsync(
                    request.Email,
                    request.Password,
                    cancellationToken);

                if (tokenResult.IsFailure)
                {
                    _logger.LogWarning("Authentication failed for email: {Email} - {Error}", request.Email, tokenResult.Error);
                    return Result<LoginResponse>.Failure("Invalid email or password");
                }

                var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
                if (user == null)
                {
                    _logger.LogWarning("User not found in local database after successful Keycloak authentication: {Email}", request.Email);
                    
                    var syncResult = await SyncUserFromKeycloakByEmailAsync(request.Email, cancellationToken);
                    if (syncResult.IsFailure)
                    {
                        return Result<LoginResponse>.Failure("User account synchronization failed");
                    }
                    user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
                }

                if (user == null)
                {
                    return Result<LoginResponse>.Failure("User account not found");
                }

                if (!user.IsActive)
                {
                    return Result<LoginResponse>.Failure("User account is disabled");
                }

                var updateResult = await UpdateLastLoginAsync(user.KeycloakId, cancellationToken);
                if (updateResult.IsSuccess)
                {
                    user = updateResult.Value.ToEntity();
                }

                var response = new LoginResponse
                {
                    AccessToken = tokenResult.Value.AccessToken,
                    RefreshToken = tokenResult.Value.RefreshToken,
                    ExpiresIn = tokenResult.Value.ExpiresIn,
                    User = user.ToDto()
                };

                _logger.LogInformation("User logged in successfully: {UserId} - {Email}", user.Id, user.Email);

                return Result<LoginResponse>.Success(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user login for email: {Email}", request.Email);
                return Result<LoginResponse>.Failure("An error occurred during login");
            }
        }

        public async Task<Result<LoginResponse>> LoginWithPhoneAsync(LoginWithPhoneRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var tokenResult = await _keycloakAdminService.AuthenticateUserWithPhoneAsync(
                    request.PhoneNumber,
                    request.Password,
                    cancellationToken);

                if (tokenResult.IsFailure)
                {
                    _logger.LogWarning("Authentication failed for phone: {PhoneNumber} - {Error}", request.PhoneNumber, tokenResult.Error);
                    return Result<LoginResponse>.Failure("Invalid phone number or password");
                }

                var user = await _userRepository.GetByPhoneNumberAsync(request.PhoneNumber, cancellationToken);
                if (user == null)
                {
                    _logger.LogWarning("User not found in local database after successful Keycloak authentication: {PhoneNumber}", request.PhoneNumber);
                    
                    // Try to get user from Keycloak and sync
                    var keycloakUserResult = await _keycloakAdminService.GetUserByPhoneNumberAsync(request.PhoneNumber, cancellationToken);
                    if (keycloakUserResult.IsSuccess && keycloakUserResult.Value != null)
                    {
                        var syncResult = await SyncUserFromKeycloakAsync(keycloakUserResult.Value.Id, cancellationToken);
                        if (syncResult.IsFailure)
                        {
                            return Result<LoginResponse>.Failure("User account synchronization failed");
                        }
                        user = await _userRepository.GetByPhoneNumberAsync(request.PhoneNumber, cancellationToken);
                    }
                }

                if (user == null)
                {
                    return Result<LoginResponse>.Failure("User account not found");
                }

                if (!user.IsActive)
                {
                    return Result<LoginResponse>.Failure("User account is disabled");
                }

                var updateResult = await UpdateLastLoginAsync(user.KeycloakId, cancellationToken);
                if (updateResult.IsSuccess)
                {
                    user = updateResult.Value.ToEntity();
                }

                var response = new LoginResponse
                {
                    AccessToken = tokenResult.Value.AccessToken,
                    RefreshToken = tokenResult.Value.RefreshToken,
                    ExpiresIn = tokenResult.Value.ExpiresIn,
                    User = user.ToDto()
                };

                _logger.LogInformation("User logged in successfully: {UserId} - {PhoneNumber}", user.Id, user.PhoneNumber);

                return Result<LoginResponse>.Success(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user login for phone: {PhoneNumber}", request.PhoneNumber);
                return Result<LoginResponse>.Failure("An error occurred during login");
            }
        }

        public async Task<Result<RefreshTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.RefreshToken))
                {
                    return Result<RefreshTokenResponse>.Failure("Refresh token is required");
                }

                var tokenResult = await _keycloakAdminService.RefreshTokenAsync(request.RefreshToken, cancellationToken);

                if (tokenResult.IsFailure)
                {
                    _logger.LogWarning("Token refresh failed: {Error}", tokenResult.Error);
                    return Result<RefreshTokenResponse>.Failure("Invalid or expired refresh token");
                }

                var response = new RefreshTokenResponse
                {
                    AccessToken = tokenResult.Value.AccessToken,
                    RefreshToken = tokenResult.Value.RefreshToken,
                    ExpiresIn = tokenResult.Value.ExpiresIn,
                    TokenType = tokenResult.Value.TokenType
                };

                _logger.LogInformation("Token refreshed successfully");

                return Result<RefreshTokenResponse>.Success(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return Result<RefreshTokenResponse>.Failure("An error occurred during token refresh");
            }
        }

        public async Task<Result<UserProfileDto>> GetUserProfileAsync(string keycloakId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userRepository.GetByKeycloakIdAsync(keycloakId, cancellationToken);
                if (user == null)
                {
                    return Result<UserProfileDto>.Failure("User not found");
                }

                return Result<UserProfileDto>.Success(user.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user profile for KeycloakId: {KeycloakId}", keycloakId);
                return Result<UserProfileDto>.Failure("An error occurred while retrieving user profile");
            }
        }

        public async Task<Result<UserProfileDto>> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(email);
                if (user == null)
                {
                    return Result<UserProfileDto>.Failure("User not found");
                }

                return Result<UserProfileDto>.Success(user.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user by email: {Email}", email);
                return Result<UserProfileDto>.Failure("An error occurred while retrieving user");
            }
        }

        public async Task<Result<UserProfileDto>> GetUserByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userRepository.GetByPhoneNumberAsync(phoneNumber, cancellationToken);
                if (user == null)
                {
                    return Result<UserProfileDto>.Failure("User not found");
                }

                return Result<UserProfileDto>.Success(user.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user by phone number: {PhoneNumber}", phoneNumber);
                return Result<UserProfileDto>.Failure("An error occurred while retrieving user");
            }
        }

        public async Task<Result<UserProfileDto>> UpdateLastLoginAsync(string keycloakId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userRepository.GetByKeycloakIdAsync(keycloakId, cancellationToken);
                if (user == null)
                {
                    return Result<UserProfileDto>.Failure("User not found");
                }

                user.LastLoginAt = DateTime.UtcNow;
                var updatedUser = await _userRepository.UpdateAsync(user, cancellationToken);

                return Result<UserProfileDto>.Success(updatedUser.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating last login for KeycloakId: {KeycloakId}", keycloakId);
                return Result<UserProfileDto>.Failure("An error occurred while updating last login");
            }
        }

        public async Task<Result<UserProfileDto>> SyncUserFromKeycloakAsync(string keycloakId, CancellationToken cancellationToken = default)
        {
            try
            {
                var keycloakUserResult = await _keycloakAdminService.GetUserInfoAsync(keycloakId, cancellationToken);
                if (keycloakUserResult.IsFailure)
                {
                    return Result<UserProfileDto>.Failure($"Failed to retrieve user from Keycloak: {keycloakUserResult.Error}");
                }

                var keycloakUser = keycloakUserResult.Value;
                var existingUser = await _userRepository.GetByKeycloakIdAsync(keycloakId);

                User user;
                if (existingUser != null)
                {
                    existingUser.Email = keycloakUser.Email;
                    existingUser.PhoneNumber = keycloakUser.PhoneNumber;
                    existingUser.FirstName = keycloakUser.FirstName;
                    existingUser.LastName = keycloakUser.LastName;
                    existingUser.IsActive = keycloakUser.Enabled;
                    existingUser.IsEmailConfirmed = keycloakUser.EmailVerified;
                    existingUser.IsPhoneConfirmed = keycloakUser.PhoneNumberVerified;

                    user = await _userRepository.UpdateAsync(existingUser, cancellationToken);
                }
                else
                {
                    // Check if email or phone number already exists
                    if (!string.IsNullOrEmpty(keycloakUser.Email))
                    {
                        var emailExists = await _userRepository.EmailExistsAsync(keycloakUser.Email, cancellationToken: cancellationToken);
                        if (emailExists)
                        {
                            return Result<UserProfileDto>.Failure("A user with this email already exists in the local database");
                        }
                    }

                    if (!string.IsNullOrEmpty(keycloakUser.PhoneNumber))
                    {
                        var phoneExists = await _userRepository.PhoneNumberExistsAsync(keycloakUser.PhoneNumber, cancellationToken: cancellationToken);
                        if (phoneExists)
                        {
                            return Result<UserProfileDto>.Failure("A user with this phone number already exists in the local database");
                        }
                    }

                    user = new User
                    {
                        KeycloakId = keycloakId,
                        Email = keycloakUser.Email ?? string.Empty,
                        PhoneNumber = keycloakUser.PhoneNumber,
                        FirstName = keycloakUser.FirstName,
                        LastName = keycloakUser.LastName,
                        IsActive = keycloakUser.Enabled,
                        IsEmailConfirmed = keycloakUser.EmailVerified,
                        IsPhoneConfirmed = keycloakUser.PhoneNumberVerified
                    };

                    // Ensure email is not empty as it's required
                    if (string.IsNullOrEmpty(user.Email))
                    {
                        user.Email = $"user_{keycloakId}@temp.makitii.com";
                    }

                    user = await _userRepository.CreateAsync(user, cancellationToken);
                }

                _logger.LogInformation("User synced from Keycloak: {UserId} - {Email}", user.Id, user.Email);

                return Result<UserProfileDto>.Success(user.ToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing user from Keycloak: {KeycloakId}", keycloakId);
                return Result<UserProfileDto>.Failure("An error occurred while syncing user from Keycloak");
            }
        }

        public async Task<Result> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Attempting to logout user with refresh token");

                var result = await _keycloakAdminService.LogoutUserAsync(request.RefreshToken, cancellationToken);
                
                if (result.IsSuccess)
                {
                    _logger.LogInformation("User logged out successfully");
                    return Result.Success();
                }

                _logger.LogWarning("Logout failed: {Error}", result.Error);
                return Result.Failure(result.Error!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return Result.Failure("An error occurred during logout");
            }
        }

        private Task<Result<UserProfileDto>> SyncUserFromKeycloakByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Attempting to sync user by email from Keycloak: {Email}", email);
                
                return Task.FromResult(Result<UserProfileDto>.Failure("User synchronization by email not implemented. User must be created through registration."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing user from Keycloak by email: {Email}", email);
                return Task.FromResult(Result<UserProfileDto>.Failure("An error occurred while syncing user"));
            }
        }
    }

    public static class UserProfileDtoExtensions
    {
        public static User ToEntity(this UserProfileDto dto)
        {
            return new User
            {
                Id = dto.Id,
                KeycloakId = dto.KeycloakId,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                IsEmailConfirmed = dto.IsEmailConfirmed,
                IsPhoneConfirmed = dto.IsPhoneConfirmed,
                LastLoginAt = dto.LastLoginAt,
                ProfileImageUrl = dto.ProfileImageUrl,
                Bio = dto.Bio,
                City = dto.City,
                Country = dto.Country,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt,
                IsActive = true
            };
        }
    }
}