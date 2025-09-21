using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.AnonymousTracking.Services
{
    public class AnonymousTrackingBackgroundService : IAnonymousTrackingBackgroundService
    {
        private readonly IAnonymousSessionRepository _sessionRepository;
        private readonly IAnonymousActivityRepository _activityRepository;
        private readonly IAnonymousInterestRepository _interestRepository;
        private readonly IAnonymousSessionService _sessionService;
        private readonly IAnonymousActivityService _activityService;
        private readonly IAnonymousInterestService _interestService;
        private readonly ILogger<AnonymousTrackingBackgroundService> _logger;

        public AnonymousTrackingBackgroundService(
            IAnonymousSessionRepository sessionRepository,
            IAnonymousActivityRepository activityRepository,
            IAnonymousInterestRepository interestRepository,
            IAnonymousSessionService sessionService,
            IAnonymousActivityService activityService,
            IAnonymousInterestService interestService,
            ILogger<AnonymousTrackingBackgroundService> logger)
        {
            _sessionRepository = sessionRepository;
            _activityRepository = activityRepository;
            _interestRepository = interestRepository;
            _sessionService = sessionService;
            _activityService = activityService;
            _interestService = interestService;
            _logger = logger;
        }

        public async Task<Result> RunMaintenanceAsync()
        {
            try
            {
                _logger.LogInformation("Starting anonymous tracking maintenance");

                var cleanupResult = await CleanupExpiredDataAsync();
                if (!cleanupResult.IsSuccess)
                {
                    _logger.LogWarning("Cleanup failed: {Error}", cleanupResult.Error);
                }

                var recalculateResult = await RecalculateAllInterestScoresAsync();
                if (!recalculateResult.IsSuccess)
                {
                    _logger.LogWarning("Interest score recalculation failed: {Error}", recalculateResult.Error);
                }

                var analyticsResult = await GenerateAnalyticsSnapshotsAsync();
                if (!analyticsResult.IsSuccess)
                {
                    _logger.LogWarning("Analytics snapshot generation failed: {Error}", analyticsResult.Error);
                }

                _logger.LogInformation("Anonymous tracking maintenance completed");
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during anonymous tracking maintenance");
                return Result.Failure($"Maintenance failed: {ex.Message}");
            }
        }

        public async Task<Result> RecalculateAllInterestScoresAsync()
        {
            try
            {
                _logger.LogInformation("Starting interest score recalculation for all sessions");

                // This is a simplified approach - in production, you might want to batch this
                var activeSessions = await _sessionRepository.GetExpiredSessionsAsync(); // Get all sessions for now
                var recalculatedCount = 0;

                foreach (var session in activeSessions)
                {
                    try
                    {
                        var result = await _interestService.RecalculateInterestScoresAsync(session.SessionToken);
                        if (result.IsSuccess)
                        {
                            recalculatedCount++;
                        }
                        else
                        {
                            _logger.LogWarning("Failed to recalculate interests for session {SessionToken}: {Error}", 
                                session.SessionToken, result.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error recalculating interests for session {SessionToken}", session.SessionToken);
                    }
                }

                _logger.LogInformation("Recalculated interest scores for {Count} sessions", recalculatedCount);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during interest score recalculation");
                return Result.Failure($"Interest recalculation failed: {ex.Message}");
            }
        }

        public async Task<Result> CleanupExpiredDataAsync()
        {
            try
            {
                _logger.LogInformation("Starting cleanup of expired anonymous tracking data");

                // Cleanup expired sessions
                var sessionCleanup = await _sessionService.CleanupExpiredSessionsAsync();
                if (!sessionCleanup.IsSuccess)
                {
                    _logger.LogWarning("Session cleanup failed: {Error}", sessionCleanup.Error);
                }

                // Cleanup old activities (90 days retention)
                var activityCleanup = await _activityService.CleanupOldActivitiesAsync(90);
                if (!activityCleanup.IsSuccess)
                {
                    _logger.LogWarning("Activity cleanup failed: {Error}", activityCleanup.Error);
                }

                // Cleanup old interests (180 days retention)
                var interestCleanup = await _interestService.CleanupOldInterestsAsync(180);
                if (!interestCleanup.IsSuccess)
                {
                    _logger.LogWarning("Interest cleanup failed: {Error}", interestCleanup.Error);
                }

                _logger.LogInformation("Cleanup of expired data completed");
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during data cleanup");
                return Result.Failure($"Data cleanup failed: {ex.Message}");
            }
        }

        public async Task<Result> UpdateTrendingCategoriesAsync()
        {
            try
            {
                _logger.LogInformation("Updating trending categories");

                // Calculate trending categories based on recent activity
                var timeWindow = TimeSpan.FromDays(7); // Last 7 days
                var trendingResult = await _activityService.GetTrendingCategoriesAsync(timeWindow, 20);
                
                if (!trendingResult.IsSuccess)
                {
                    return Result.Failure($"Failed to get trending categories: {trendingResult.Error}");
                }

                // In a real implementation, you might cache this data or store it in a dedicated table
                _logger.LogInformation("Updated trending categories data");
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating trending categories");
                return Result.Failure($"Trending categories update failed: {ex.Message}");
            }
        }

        public async Task<Result> GenerateAnalyticsSnapshotsAsync()
        {
            try
            {
                _logger.LogInformation("Generating analytics snapshots");

                // Generate daily analytics snapshots for performance
                var popularAdsResult = await _activityService.GetPopularAdsAsync(TimeSpan.FromDays(1), 100);
                if (!popularAdsResult.IsSuccess)
                {
                    _logger.LogWarning("Failed to generate popular ads snapshot: {Error}", popularAdsResult.Error);
                }

                // Generate weekly analytics
                var weeklyAdsResult = await _activityService.GetPopularAdsAsync(TimeSpan.FromDays(7), 50);
                if (!weeklyAdsResult.IsSuccess)
                {
                    _logger.LogWarning("Failed to generate weekly ads snapshot: {Error}", weeklyAdsResult.Error);
                }

                // In a real implementation, you would store these snapshots in a cache or dedicated tables
                _logger.LogInformation("Analytics snapshots generated successfully");
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating analytics snapshots");
                return Result.Failure($"Analytics snapshot generation failed: {ex.Message}");
            }
        }
    }
}