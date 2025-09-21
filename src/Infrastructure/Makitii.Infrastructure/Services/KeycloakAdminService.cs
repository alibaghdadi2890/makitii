using Microsoft.Extensions.Options;
using Makitii.Application.Common.Configuration;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Common;
using System.Text.Json;
using System.Text;
using Makitii.Infrastructure.Extensions;

namespace Makitii.Infrastructure.Services
{
    public class KeycloakAdminService : IKeycloakAdminService
    {
        private readonly KeycloakAdminSettings _adminSettings;
        private readonly KeycloakSettings _keycloakSettings;
        private readonly HttpClient _httpClient;

        public KeycloakAdminService(
            IOptions<KeycloakAdminSettings> adminOptions,
            IOptions<KeycloakSettings> keycloakOptions,
            HttpClient httpClient)
        {
            _adminSettings = adminOptions.Value;
            _keycloakSettings = keycloakOptions.Value;
            _httpClient = httpClient;
        }

        private async Task<string> GetAdminTokenAsync(CancellationToken cancellationToken = default)
        {
            var tokenUrl = $"{_adminSettings.Url}/realms/{_adminSettings.AuthRealm}/protocol/openid-connect/token";

            var formData = new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["client_id"] = _adminSettings.ClientId,
                ["username"] = _adminSettings.Username,
                ["password"] = _adminSettings.Password
            };

            if (!string.IsNullOrEmpty(_adminSettings.ClientSecret))
            {
                formData["client_secret"] = _adminSettings.ClientSecret;
            }

            var formContent = new FormUrlEncodedContent(formData);

            var response = await _httpClient.PostAsync(tokenUrl, formContent, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to get admin token: {responseContent}");
            }

            var tokenResponse = JsonSerializer.Deserialize<JsonElement>(responseContent, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());
            return tokenResponse.GetProperty("access_token").GetString() ?? throw new Exception("No access token in response");
        }

        public async Task<Result<string>> CreateUserAsync(string email, string password, string firstName, string lastName, CancellationToken cancellationToken = default)
        {
            return await CreateUserAsync(email, password, firstName, lastName, null, cancellationToken);
        }

        public async Task<Result<string>> CreateUserAsync(string email, string password, string firstName, string lastName, Dictionary<string, string>? attributes, CancellationToken cancellationToken = default)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync(cancellationToken);

                var createUserUrl = $"{_adminSettings.Url}/admin/realms/{_adminSettings.Realm}/users";

                var userPayload = new
                {
                    username = email.ToLowerInvariant(),
                    email = email.ToLowerInvariant(),
                    firstName,
                    lastName,
                    enabled = true,
                    emailVerified = false,
                    attributes = attributes ?? new Dictionary<string, string>(),
                    credentials = new[]
                    {
                        new
                        {
                            type = "password",
                            value = password,
                            temporary = false
                        }
                    }
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(userPayload, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions()), Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.PostAsync(createUserUrl, jsonContent, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    // Get the created user's ID from the location header
                    var locationHeader = response.Headers.Location?.ToString();
                    if (!string.IsNullOrEmpty(locationHeader))
                    {
                        var userId = locationHeader.Split('/').Last();
                        return Result<string>.Success(userId);
                    }

                    // Fallback: search for the user by email
                    var getUsersUrl = $"{_adminSettings.Url}/admin/realms/{_adminSettings.Realm}/users?email={email.ToLowerInvariant()}";
                    var getUsersResponse = await _httpClient.GetAsync(getUsersUrl, cancellationToken);
                    
                    if (getUsersResponse.IsSuccessStatusCode)
                    {
                        var usersContent = await getUsersResponse.Content.ReadAsStringAsync(cancellationToken);
                        var users = JsonSerializer.Deserialize<JsonElement[]>(usersContent, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());
                        
                        if (users?.Length > 0 && users[0].TryGetProperty("id", out var idProperty))
                        {
                            return Result<string>.Success(idProperty.GetString() ?? string.Empty);
                        }
                    }
                }

                return Result<string>.Failure($"Failed to create user in Keycloak: {responseContent}");
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Error creating user in Keycloak: {ex.Message}");
            }
        }

        public async Task<Result<TokenResponse>> AuthenticateUserAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            try
            {
                var tokenUrl = $"{_adminSettings.Url}/realms/{_keycloakSettings.User.Realm}/protocol/openid-connect/token";

                var formData = new Dictionary<string, string>
                {
                    ["grant_type"] = "password",
                    ["client_id"] = _keycloakSettings.User.ClientId,
                    ["client_secret"] = _keycloakSettings.User.ClientSecret,
                    ["username"] = email.ToLowerInvariant(),
                    ["password"] = password
                };

                var formContent = new FormUrlEncodedContent(formData);

                var response = await _httpClient.PostAsync(tokenUrl, formContent, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var tokenResponse = JsonSerializer.Deserialize<JsonElement>(responseContent, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());
                    
                    return Result<TokenResponse>.Success(new TokenResponse
                    {
                        AccessToken = tokenResponse.GetProperty("access_token").GetString() ?? string.Empty,
                        RefreshToken = tokenResponse.GetProperty("refresh_token").GetString() ?? string.Empty,
                        ExpiresIn = tokenResponse.GetProperty("expires_in").GetInt32(),
                        TokenType = tokenResponse.GetProperty("token_type").GetString() ?? string.Empty
                    });
                }

                return Result<TokenResponse>.Failure($"Authentication failed: {responseContent}");
            }
            catch (Exception ex)
            {
                return Result<TokenResponse>.Failure($"Error during authentication: {ex.Message}");
            }
        }

        public async Task<Result<string>> CreateUserWithPhoneAsync(string phoneNumber, string password, string firstName, string lastName, string? email = null, CancellationToken cancellationToken = default)
        {
            return await CreateUserWithPhoneAsync(phoneNumber, password, firstName, lastName, email, null, cancellationToken);
        }

        public async Task<Result<string>> CreateUserWithPhoneAsync(string phoneNumber, string password, string firstName, string lastName, string? email, Dictionary<string, string>? attributes, CancellationToken cancellationToken = default)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync(cancellationToken);

                var createUserUrl = $"{_adminSettings.Url}/admin/realms/{_adminSettings.Realm}/users";

                // Merge custom attributes with default phone attributes
                var keycloakAttributes = new Dictionary<string, string[]>
                {
                    ["phoneNumber"] = new[] { phoneNumber },
                    ["phoneNumberVerified"] = new[] { "false" }
                };

                if (attributes != null)
                {
                    foreach (var attr in attributes)
                    {
                        keycloakAttributes[attr.Key] = new[] { attr.Value };
                    }
                }

                var userPayload = new
                {
                    username = phoneNumber, // Use phone number as username
                    email = email?.ToLowerInvariant(),
                    firstName,
                    lastName,
                    enabled = true,
                    emailVerified = !string.IsNullOrEmpty(email) ? false : (bool?)null,
                    attributes = keycloakAttributes,
                    credentials = new[]
                    {
                        new
                        {
                            type = "password",
                            value = password,
                            temporary = false
                        }
                    }
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(userPayload, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions()), Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.PostAsync(createUserUrl, jsonContent, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    // Get the created user's ID from the location header
                    var locationHeader = response.Headers.Location?.ToString();
                    if (!string.IsNullOrEmpty(locationHeader))
                    {
                        var userId = locationHeader.Split('/').Last();
                        return Result<string>.Success(userId);
                    }

                    // Fallback: search for the user by phone number
                    var getUserResult = await GetUserByPhoneNumberAsync(phoneNumber, cancellationToken);
                    if (getUserResult.IsSuccess && getUserResult.Value != null)
                    {
                        return Result<string>.Success(getUserResult.Value.Id);
                    }
                }

                return Result<string>.Failure($"Failed to create user in Keycloak: {responseContent}");
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Error creating user in Keycloak: {ex.Message}");
            }
        }

        public async Task<Result<TokenResponse>> AuthenticateUserWithPhoneAsync(string phoneNumber, string password, CancellationToken cancellationToken = default)
        {
            try
            {
                var tokenUrl = $"{_adminSettings.Url}/realms/{_keycloakSettings.User.Realm}/protocol/openid-connect/token";

                var formData = new Dictionary<string, string>
                {
                    ["grant_type"] = "password",
                    ["client_id"] = _keycloakSettings.User.ClientId,
                    ["client_secret"] = _keycloakSettings.User.ClientSecret,
                    ["username"] = phoneNumber, // Use phone number as username
                    ["password"] = password
                };

                var formContent = new FormUrlEncodedContent(formData);

                var response = await _httpClient.PostAsync(tokenUrl, formContent, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var tokenResponse = JsonSerializer.Deserialize<JsonElement>(responseContent, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());
                    
                    return Result<TokenResponse>.Success(new TokenResponse
                    {
                        AccessToken = tokenResponse.GetProperty("access_token").GetString() ?? string.Empty,
                        RefreshToken = tokenResponse.GetProperty("refresh_token").GetString() ?? string.Empty,
                        ExpiresIn = tokenResponse.GetProperty("expires_in").GetInt32(),
                        TokenType = tokenResponse.GetProperty("token_type").GetString() ?? string.Empty
                    });
                }

                return Result<TokenResponse>.Failure($"Authentication failed: {responseContent}");
            }
            catch (Exception ex)
            {
                return Result<TokenResponse>.Failure($"Error during authentication: {ex.Message}");
            }
        }

        public async Task<Result<UserInfo>> GetUserInfoAsync(string keycloakId, CancellationToken cancellationToken = default)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync(cancellationToken);

                var getUserUrl = $"{_adminSettings.Url}/admin/realms/{_adminSettings.Realm}/users/{keycloakId}";

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.GetAsync(getUserUrl, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var user = JsonSerializer.Deserialize<JsonElement>(responseContent, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());
                    
                    return Result<UserInfo>.Success(MapUserInfo(user));
                }

                return Result<UserInfo>.Failure("User not found in Keycloak");
            }
            catch (Exception ex)
            {
                return Result<UserInfo>.Failure($"Error retrieving user from Keycloak: {ex.Message}");
            }
        }

        public async Task<Result<UserInfo>> GetUserByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync(cancellationToken);

                // Search for users by phone number in attributes
                var searchUrl = $"{_adminSettings.Url}/admin/realms/{_adminSettings.Realm}/users?q=phoneNumber:{phoneNumber}";

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.GetAsync(searchUrl, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var users = JsonSerializer.Deserialize<JsonElement[]>(responseContent);
                    
                    if (users?.Length > 0)
                    {
                        // Find the user with exact phone number match
                        foreach (var user in users)
                        {
                            if (user.TryGetProperty("attributes", out var attributes) &&
                                attributes.TryGetProperty("phoneNumber", out var phoneNumbers) &&
                                phoneNumbers.ValueKind == JsonValueKind.Array)
                            {
                                var phoneNumberArray = phoneNumbers.EnumerateArray();
                                if (phoneNumberArray.Any(p => p.GetString() == phoneNumber))
                                {
                                    return Result<UserInfo>.Success(MapUserInfo(user));
                                }
                            }
                        }
                    }
                }

                return Result<UserInfo>.Failure("User not found");
            }
            catch (Exception ex)
            {
                return Result<UserInfo>.Failure($"Error retrieving user by phone number: {ex.Message}");
            }
        }

        public async Task<Result> UpdateUserAsync(string keycloakId, string firstName, string lastName, string? email = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync(cancellationToken);

                var updateUserUrl = $"{_adminSettings.Url}/admin/realms/{_adminSettings.Realm}/users/{keycloakId}";

                var updatePayload = new Dictionary<string, object>
                {
                    ["firstName"] = firstName,
                    ["lastName"] = lastName
                };

                if (!string.IsNullOrEmpty(email))
                {
                    updatePayload["email"] = email.ToLowerInvariant();
                    updatePayload["username"] = email.ToLowerInvariant();
                }

                var jsonContent = new StringContent(JsonSerializer.Serialize(updatePayload), Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.PutAsync(updateUserUrl, jsonContent, cancellationToken);
                
                return response.IsSuccessStatusCode 
                    ? Result.Success() 
                    : Result.Failure("Failed to update user in Keycloak");
            }
            catch (Exception ex)
            {
                return Result.Failure($"Error updating user in Keycloak: {ex.Message}");
            }
        }

        public async Task<Result> SetUserPasswordAsync(string keycloakId, string password, bool temporary = false, CancellationToken cancellationToken = default)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync(cancellationToken);

                var setPasswordUrl = $"{_adminSettings.Url}/admin/realms/{_adminSettings.Realm}/users/{keycloakId}/reset-password";

                var passwordPayload = new
                {
                    type = "password",
                    value = password,
                    temporary
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(passwordPayload), Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.PutAsync(setPasswordUrl, jsonContent, cancellationToken);
                
                return response.IsSuccessStatusCode 
                    ? Result.Success() 
                    : Result.Failure("Failed to set user password in Keycloak");
            }
            catch (Exception ex)
            {
                return Result.Failure($"Error setting user password in Keycloak: {ex.Message}");
            }
        }

        public async Task<Result> EnableUserAsync(string keycloakId, CancellationToken cancellationToken = default)
        {
            return await UpdateUserEnabledStatusAsync(keycloakId, true, cancellationToken);
        }

        public async Task<Result> DisableUserAsync(string keycloakId, CancellationToken cancellationToken = default)
        {
            return await UpdateUserEnabledStatusAsync(keycloakId, false, cancellationToken);
        }

        public async Task<Result> DeleteUserAsync(string keycloakId, CancellationToken cancellationToken = default)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync(cancellationToken);

                var deleteUserUrl = $"{_adminSettings.Url}/admin/realms/{_adminSettings.Realm}/users/{keycloakId}";

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.DeleteAsync(deleteUserUrl, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    return Result.Success();
                }

                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                return Result.Failure($"Failed to delete user from Keycloak: {response.StatusCode} - {responseContent}");
            }
            catch (Exception ex)
            {
                return Result.Failure($"Error deleting user from Keycloak: {ex.Message}");
            }
        }

        private async Task<Result> UpdateUserEnabledStatusAsync(string keycloakId, bool enabled, CancellationToken cancellationToken = default)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync(cancellationToken);

                var updateUserUrl = $"{_adminSettings.Url}/admin/realms/{_adminSettings.Realm}/users/{keycloakId}";

                var updatePayload = new
                {
                    enabled
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(updatePayload), Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.PutAsync(updateUserUrl, jsonContent, cancellationToken);
                
                return response.IsSuccessStatusCode 
                    ? Result.Success() 
                    : Result.Failure($"Failed to {(enabled ? "enable" : "disable")} user in Keycloak");
            }
            catch (Exception ex)
            {
                return Result.Failure($"Error {(enabled ? "enabling" : "disabling")} user in Keycloak: {ex.Message}");
            }
        }

        private static UserInfo MapUserInfo(JsonElement user)
        {
            // Extract phone number and verification status from attributes
            string? phoneNumber = null;
            bool phoneNumberVerified = false;

            if (user.TryGetProperty("attributes", out var attributes))
            {
                if (attributes.TryGetProperty("phoneNumber", out var phoneNumbers) &&
                    phoneNumbers.ValueKind == JsonValueKind.Array)
                {
                    var phoneNumberArray = phoneNumbers.EnumerateArray();
                    phoneNumber = phoneNumberArray.FirstOrDefault().GetString();
                }

                if (attributes.TryGetProperty("phoneNumberVerified", out var phoneVerified) &&
                    phoneVerified.ValueKind == JsonValueKind.Array)
                {
                    var phoneVerifiedArray = phoneVerified.EnumerateArray();
                    bool.TryParse(phoneVerifiedArray.FirstOrDefault().GetString(), out phoneNumberVerified);
                }
            }

            return new UserInfo
            {
                Id = user.TryGetProperty("id", out var id) ? id.GetString() ?? string.Empty : string.Empty,
                Email = user.TryGetProperty("email", out var email) ? email.GetString() ?? string.Empty : string.Empty,
                PhoneNumber = phoneNumber,
                FirstName = user.TryGetProperty("firstName", out var firstName) ? firstName.GetString() ?? string.Empty : string.Empty,
                LastName = user.TryGetProperty("lastName", out var lastName) ? lastName.GetString() ?? string.Empty : string.Empty,
                Enabled = user.TryGetProperty("enabled", out var enabled) && enabled.GetBoolean(),
                EmailVerified = user.TryGetProperty("emailVerified", out var emailVerified) && emailVerified.GetBoolean(),
                PhoneNumberVerified = phoneNumberVerified,
                CreatedTimestamp = user.TryGetProperty("createdTimestamp", out var createdTimestamp) 
                    ? DateTimeOffset.FromUnixTimeMilliseconds(createdTimestamp.GetInt64()).DateTime
                    : null
            };
        }

        public async Task<Result<TokenResponse>> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            try
            {
                var tokenUrl = $"{_adminSettings.Url}/realms/{_keycloakSettings.User.Realm}/protocol/openid-connect/token";

                var formData = new Dictionary<string, string>
                {
                    ["grant_type"] = "refresh_token",
                    ["client_id"] = _keycloakSettings.User.ClientId,
                    ["client_secret"] = _keycloakSettings.User.ClientSecret,
                    ["refresh_token"] = refreshToken
                };

                var formContent = new FormUrlEncodedContent(formData);

                var response = await _httpClient.PostAsync(tokenUrl, formContent, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var tokenResponse = JsonSerializer.Deserialize<JsonElement>(responseContent, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());
                    
                    return Result<TokenResponse>.Success(new TokenResponse
                    {
                        AccessToken = tokenResponse.GetProperty("access_token").GetString() ?? string.Empty,
                        RefreshToken = tokenResponse.GetProperty("refresh_token").GetString() ?? string.Empty,
                        ExpiresIn = tokenResponse.GetProperty("expires_in").GetInt32(),
                        TokenType = tokenResponse.GetProperty("token_type").GetString() ?? string.Empty
                    });
                }

                return Result<TokenResponse>.Failure($"Token refresh failed: {responseContent}");
            }
            catch (Exception ex)
            {
                return Result<TokenResponse>.Failure($"Error during token refresh: {ex.Message}");
            }
        }

        public async Task<Result> LogoutUserAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            try
            {
                var logoutUrl = $"{_adminSettings.Url}/realms/{_keycloakSettings.User.Realm}/protocol/openid-connect/logout";

                var formData = new Dictionary<string, string>
                {
                    ["client_id"] = _keycloakSettings.User.ClientId,
                    ["client_secret"] = _keycloakSettings.User.ClientSecret,
                    ["refresh_token"] = refreshToken
                };

                var formContent = new FormUrlEncodedContent(formData);

                var response = await _httpClient.PostAsync(logoutUrl, formContent, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    return Result.Success();
                }

                return Result.Failure($"Logout failed: {responseContent}");
            }
            catch (Exception ex)
            {
                return Result.Failure($"Error during logout: {ex.Message}");
            }
        }
    }
}