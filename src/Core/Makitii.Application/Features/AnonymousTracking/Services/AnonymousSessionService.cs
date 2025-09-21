using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Application.Features.AnonymousTracking.Mapping;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;

namespace Makitii.Application.Features.AnonymousTracking.Services
{
    public class AnonymousSessionService : IAnonymousSessionService
    {
        private readonly IAnonymousSessionRepository _sessionRepository;
        private readonly IAnonymousActivityRepository _activityRepository;
        private readonly IAnonymousInterestRepository _interestRepository;

        public AnonymousSessionService(
            IAnonymousSessionRepository sessionRepository,
            IAnonymousActivityRepository activityRepository,
            IAnonymousInterestRepository interestRepository)
        {
            _sessionRepository = sessionRepository;
            _activityRepository = activityRepository;
            _interestRepository = interestRepository;
        }

        public async Task<Result<AnonymousSessionDto>> CreateSessionAsync(CreateAnonymousSessionRequest request)
        {
            try
            {
                var sessionToken = GenerateSessionToken();
                var expiresAt = request.ExpiryHours.HasValue 
                    ? DateTime.UtcNow.AddHours(request.ExpiryHours.Value)
                    : DateTime.UtcNow.AddDays(7); // Default 7 days

                var session = new AnonymousSession
                {
                    Id = Guid.NewGuid(),
                    SessionToken = sessionToken,
                    IpAddress = request.IpAddress,
                    UserAgent = request.UserAgent,
                    Country = request.Country,
                    City = request.City,
                    Region = request.Region,
                    LastActivityAt = DateTime.UtcNow,
                    ExpiresAt = expiresAt,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "anonymous_system"
                };

                var createdSession = await _sessionRepository.CreateAsync(session);
                var sessionDto = createdSession.ToAnonymousSessionDto();

                return Result<AnonymousSessionDto>.Success(sessionDto);
            }
            catch (Exception ex)
            {
                return Result<AnonymousSessionDto>.Failure($"Failed to create anonymous session: {ex.Message}");
            }
        }

        public async Task<Result<AnonymousSessionDto>> GetSessionAsync(string sessionToken)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenWithDetailsAsync(sessionToken);
                if (session == null)
                {
                    return Result<AnonymousSessionDto>.Failure("Session not found");
                }

                if (session.IsExpired)
                {
                    return Result<AnonymousSessionDto>.Failure("Session has expired");
                }

                var sessionDto = session.ToAnonymousSessionDto();
                return Result<AnonymousSessionDto>.Success(sessionDto);
            }
            catch (Exception ex)
            {
                return Result<AnonymousSessionDto>.Failure($"Failed to get session: {ex.Message}");
            }
        }

        public async Task<Result<AnonymousSessionDto>> GetOrCreateSessionAsync(string sessionToken, CreateAnonymousSessionRequest? createRequest = null)
        {
            var existingSession = await GetSessionAsync(sessionToken);
            if (existingSession.IsSuccess)
            {
                return existingSession;
            }

            // If session doesn't exist or is expired, create a new one
            createRequest ??= new CreateAnonymousSessionRequest();
            return await CreateSessionAsync(createRequest);
        }

        public async Task<Result> UpdateLastActivityAsync(string sessionToken)
        {
            try
            {
                await _sessionRepository.UpdateLastActivityAsync(sessionToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to update last activity: {ex.Message}");
            }
        }

        public async Task<Result> UpdateSessionLocationAsync(UpdateSessionLocationRequest request)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(request.SessionToken);
                if (session == null)
                {
                    return Result.Failure("Session not found");
                }

                session.Country = request.Country ?? session.Country;
                session.City = request.City ?? session.City;
                session.Region = request.Region ?? session.Region;
                session.UpdatedAt = DateTime.UtcNow;
                session.UpdatedBy = "anonymous_system";

                await _sessionRepository.UpdateAsync(session);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to update session location: {ex.Message}");
            }
        }

        public async Task<Result> ExtendSessionAsync(string sessionToken, int additionalHours = 24)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result.Failure("Session not found");
                }

                session.ExpiresAt = session.ExpiresAt?.AddHours(additionalHours) ?? DateTime.UtcNow.AddHours(additionalHours);
                session.UpdatedAt = DateTime.UtcNow;
                session.UpdatedBy = "anonymous_system";

                await _sessionRepository.UpdateAsync(session);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to extend session: {ex.Message}");
            }
        }

        public async Task<Result<bool>> IsSessionValidAsync(string sessionToken)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                var isValid = session != null && !session.IsExpired;
                return Result<bool>.Success(isValid);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to validate session: {ex.Message}");
            }
        }

        public async Task<Result<UserActivitySummaryDto>> GetActivitySummaryAsync(string sessionToken)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<UserActivitySummaryDto>.Failure("Session not found");
                }

                var activities = await _activityRepository.GetBySessionIdAsync(session.Id);
                var interests = await _interestRepository.GetBySessionIdAsync(session.Id);

                var summary = new UserActivitySummaryDto
                {
                    SessionToken = sessionToken,
                    TotalActivities = activities.Count(),
                    UniqueAdsViewed = activities.Where(a => a.AdId.HasValue).Select(a => a.AdId).Distinct().Count(),
                    SearchQueries = activities.Count(a => a.ActivityType == Domain.Enums.AnonymousActivityType.SearchQuery),
                    CategoriesBrowsed = activities.Where(a => a.CategoryId.HasValue).Select(a => a.CategoryId).Distinct().Count(),
                    TotalDwellTime = TimeSpan.FromSeconds(activities.Where(a => a.DwellTimeSeconds.HasValue).Sum(a => a.DwellTimeSeconds.Value)),
                    FirstActivity = activities.Any() ? activities.Min(a => a.CreatedAt) : session.CreatedAt,
                    LastActivity = activities.Any() ? activities.Max(a => a.CreatedAt) : session.LastActivityAt,
                    TopCategories = interests.Select(i => new CategoryInteractionDto
                    {
                        CategoryId = i.CategoryId,
                        CategoryName = i.Category?.Name ?? "Unknown",
                        InteractionCount = i.InteractionCount,
                        InterestScore = i.InterestScore
                    }).OrderByDescending(c => c.InterestScore).Take(5).ToList()
                };

                return Result<UserActivitySummaryDto>.Success(summary);
            }
            catch (Exception ex)
            {
                return Result<UserActivitySummaryDto>.Failure($"Failed to get activity summary: {ex.Message}");
            }
        }

        public async Task<Result> CleanupExpiredSessionsAsync()
        {
            try
            {
                await _sessionRepository.DeleteExpiredSessionsAsync();
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to cleanup expired sessions: {ex.Message}");
            }
        }

        public string GenerateSessionToken()
        {
            return $"anon_{Guid.NewGuid():N}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        }
    }
}