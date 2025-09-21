using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Users.Services
{
    public interface IUserService
    {
        Task<Result<UserProfileDto>> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default);
        Task<Result<UserProfileDto>> RegisterWithPhoneAsync(RegisterUserWithPhoneRequest request, CancellationToken cancellationToken = default);
        Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
        Task<Result<LoginResponse>> LoginWithPhoneAsync(LoginWithPhoneRequest request, CancellationToken cancellationToken = default);
        Task<Result<RefreshTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
        Task<Result<UserProfileDto>> GetUserProfileAsync(string keycloakId, CancellationToken cancellationToken = default);
        Task<Result<UserProfileDto>> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<Result<UserProfileDto>> GetUserByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<Result<UserProfileDto>> UpdateLastLoginAsync(string keycloakId, CancellationToken cancellationToken = default);
        Task<Result<UserProfileDto>> SyncUserFromKeycloakAsync(string keycloakId, CancellationToken cancellationToken = default);
        Task<Result> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default);
    }
}