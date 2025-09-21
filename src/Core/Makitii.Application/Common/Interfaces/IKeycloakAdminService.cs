using Makitii.Domain.Common;

namespace Makitii.Application.Common.Interfaces
{
    public interface IKeycloakAdminService
    {
        Task<Result<string>> CreateUserAsync(string email, string password, string firstName, string lastName, CancellationToken cancellationToken = default);
        Task<Result<string>> CreateUserAsync(string email, string password, string firstName, string lastName, Dictionary<string, string>? attributes, CancellationToken cancellationToken = default);
        Task<Result<string>> CreateUserWithPhoneAsync(string phoneNumber, string password, string firstName, string lastName, string? email = null, CancellationToken cancellationToken = default);
        Task<Result<string>> CreateUserWithPhoneAsync(string phoneNumber, string password, string firstName, string lastName, string? email, Dictionary<string, string>? attributes, CancellationToken cancellationToken = default);
        Task<Result<TokenResponse>> AuthenticateUserAsync(string email, string password, CancellationToken cancellationToken = default);
        Task<Result<TokenResponse>> AuthenticateUserWithPhoneAsync(string phoneNumber, string password, CancellationToken cancellationToken = default);
        Task<Result<TokenResponse>> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
        Task<Result<UserInfo>> GetUserInfoAsync(string keycloakId, CancellationToken cancellationToken = default);
        Task<Result<UserInfo>> GetUserByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<Result> UpdateUserAsync(string keycloakId, string firstName, string lastName, string? email = null, CancellationToken cancellationToken = default);
        Task<Result> SetUserPasswordAsync(string keycloakId, string password, bool temporary = false, CancellationToken cancellationToken = default);
        Task<Result> EnableUserAsync(string keycloakId, CancellationToken cancellationToken = default);
        Task<Result> DisableUserAsync(string keycloakId, CancellationToken cancellationToken = default);
        Task<Result> DeleteUserAsync(string keycloakId, CancellationToken cancellationToken = default);
        Task<Result> LogoutUserAsync(string refreshToken, CancellationToken cancellationToken = default);
    }

    public class TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public string TokenType { get; set; } = string.Empty;
    }

    public class UserInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool Enabled { get; set; }
        public bool EmailVerified { get; set; }
        public bool PhoneNumberVerified { get; set; }
        public DateTime? CreatedTimestamp { get; set; }
    }
}