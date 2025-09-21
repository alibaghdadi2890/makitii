using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.AnonymousTracking.Services
{
    public interface IAnonymousSessionService
    {
        Task<Result<AnonymousSessionDto>> CreateSessionAsync(CreateAnonymousSessionRequest request);
        Task<Result<AnonymousSessionDto>> GetSessionAsync(string sessionToken);
        Task<Result<AnonymousSessionDto>> GetOrCreateSessionAsync(string sessionToken, CreateAnonymousSessionRequest? createRequest = null);
        Task<Result> UpdateLastActivityAsync(string sessionToken);
        Task<Result> UpdateSessionLocationAsync(UpdateSessionLocationRequest request);
        Task<Result> ExtendSessionAsync(string sessionToken, int additionalHours = 24);
        Task<Result<bool>> IsSessionValidAsync(string sessionToken);
        Task<Result<UserActivitySummaryDto>> GetActivitySummaryAsync(string sessionToken);
        Task<Result> CleanupExpiredSessionsAsync();
        string GenerateSessionToken();
    }
}