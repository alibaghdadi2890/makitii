using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Application.Features.AnonymousTracking.Mapping;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.AnonymousTracking.Services
{
    public class AnonymousActivityService : IAnonymousActivityService
    {
        private readonly IAnonymousSessionRepository _sessionRepository;
        private readonly IAnonymousActivityRepository _activityRepository;
        private readonly IAnonymousInterestRepository _interestRepository;

        public AnonymousActivityService(
            IAnonymousSessionRepository sessionRepository,
            IAnonymousActivityRepository activityRepository,
            IAnonymousInterestRepository interestRepository)
        {
            _sessionRepository = sessionRepository;
            _activityRepository = activityRepository;
            _interestRepository = interestRepository;
        }

        public async Task<Result<AnonymousActivityDto>> TrackActivityAsync(TrackActivityRequest request)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(request.SessionToken);
                if (session == null)
                {
                    return Result<AnonymousActivityDto>.Failure("Session not found");
                }

                if (session.IsExpired)
                {
                    return Result<AnonymousActivityDto>.Failure("Session has expired");
                }

                var activity = request.ToAnonymousActivity(session.Id);
                var createdActivity = await _activityRepository.CreateAsync(activity);

                // Update interest scores if this is a category-related activity
                if (request.CategoryId.HasValue && 
                    (request.ActivityType == AnonymousActivityType.CategoryBrowse ||
                     request.ActivityType == AnonymousActivityType.AdView))
                {
                    var scoreIncrement = request.ActivityType == AnonymousActivityType.AdView ? 2.0m : 1.0m;
                    await _interestRepository.IncrementInteractionAsync(session.Id, request.CategoryId.Value, scoreIncrement);
                }

                return Result<AnonymousActivityDto>.Success(createdActivity.ToAnonymousActivityDto());
            }
            catch (Exception ex)
            {
                return Result<AnonymousActivityDto>.Failure($"Failed to track activity: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<AnonymousActivityDto>>> GetSessionActivitiesAsync(string sessionToken, int limit = 50)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<IEnumerable<AnonymousActivityDto>>.Failure("Session not found");
                }

                var activities = await _activityRepository.GetRecentBySessionAsync(session.Id, limit);
                var dtos = activities.Select(a => a.ToAnonymousActivityDto());

                return Result<IEnumerable<AnonymousActivityDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<AnonymousActivityDto>>.Failure($"Failed to get session activities: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<AnonymousActivityDto>>> GetActivitiesByTypeAsync(string sessionToken, AnonymousActivityType activityType)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<IEnumerable<AnonymousActivityDto>>.Failure("Session not found");
                }

                var activities = await _activityRepository.GetBySessionAndTypeAsync(session.Id, activityType);
                var dtos = activities.Select(a => a.ToAnonymousActivityDto());

                return Result<IEnumerable<AnonymousActivityDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<AnonymousActivityDto>>.Failure($"Failed to get activities by type: {ex.Message}");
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
                    SearchQueries = activities.Count(a => a.ActivityType == AnonymousActivityType.SearchQuery),
                    CategoriesBrowsed = activities.Where(a => a.CategoryId.HasValue).Select(a => a.CategoryId).Distinct().Count(),
                    TotalDwellTime = TimeSpan.FromSeconds(activities.Where(a => a.DwellTimeSeconds.HasValue).Sum(a => a.DwellTimeSeconds!.Value)),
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

        public async Task<Result<Dictionary<Guid, int>>> GetPopularAdsAsync(TimeSpan? timeWindow = null, int limit = 50)
        {
            try
            {
                var popularAds = await _activityRepository.GetPopularAdsAsync(timeWindow, limit);
                return Result<Dictionary<Guid, int>>.Success(popularAds);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<Guid, int>>.Failure($"Failed to get popular ads: {ex.Message}");
            }
        }

        public async Task<Result<Dictionary<Guid, int>>> GetTrendingCategoriesAsync(TimeSpan? timeWindow = null, int limit = 20)
        {
            try
            {
                // This would need a custom repository method to get trending categories
                // For now, return an empty dictionary as placeholder
                var trending = new Dictionary<Guid, int>();
                return Result<Dictionary<Guid, int>>.Success(trending);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<Guid, int>>.Failure($"Failed to get trending categories: {ex.Message}");
            }
        }

        public async Task<Result> UpdateInterestScoresAsync(string sessionToken)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result.Failure("Session not found");
                }

                var categoryInteractions = await _activityRepository.GetCategoryInteractionCountsAsync(session.Id);
                
                foreach (var interaction in categoryInteractions)
                {
                    var categoryId = interaction.Key;
                    var count = interaction.Value;
                    
                    // Recalculate interest score based on interaction patterns
                    var scoreIncrement = count * 0.5m; // Adjust scoring algorithm as needed
                    await _interestRepository.IncrementInteractionAsync(session.Id, categoryId, scoreIncrement);
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to update interest scores: {ex.Message}");
            }
        }

        public async Task<Result> CleanupOldActivitiesAsync(int retentionDays = 90)
        {
            try
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-retentionDays);
                await _activityRepository.DeleteOldActivitiesAsync(cutoffDate);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to cleanup old activities: {ex.Message}");
            }
        }

        public async Task<Result<AnonymousActivityDto>> TrackSearchAsync(TrackSearchRequest request)
        {
            try
            {
                // Create or get anonymous session
                var sessionRequest = new CreateAnonymousSessionRequest
                {
                    IpAddress = request.IpAddress,
                    UserAgent = request.UserAgent,
                    Country = request.Country,
                    City = request.City,
                    Region = request.Region
                };

                var sessionResult = await _sessionRepository.GetByTokenAsync(request.SessionToken ?? "");
                if (sessionResult == null && !string.IsNullOrEmpty(request.SessionToken))
                {
                    return Result<AnonymousActivityDto>.Failure("Session not found");
                }

                var session = sessionResult ?? await CreateTemporarySession(sessionRequest);

                // Create search filters JSON
                var searchFilters = System.Text.Json.JsonSerializer.Serialize(new
                {
                    category_id = request.CategoryId,
                    sort_by = request.SortBy,
                    location = request.Location,
                    min_price = request.MinPrice,
                    max_price = request.MaxPrice,
                    results_count = request.ResultsCount
                });

                // Track search activity
                var activityRequest = new TrackActivityRequest
                {
                    SessionToken = session.SessionToken,
                    ActivityType = AnonymousActivityType.SearchQuery,
                    CategoryId = request.CategoryId,
                    SearchQuery = request.SearchQuery,
                    SearchFilters = searchFilters,
                    ReferrerUrl = request.ReferrerUrl,
                    PageUrl = request.PageUrl,
                    AdditionalData = System.Text.Json.JsonSerializer.Serialize(new { results_count = request.ResultsCount })
                };

                return await TrackActivityAsync(activityRequest);
            }
            catch (Exception ex)
            {
                return Result<AnonymousActivityDto>.Failure($"Failed to track search: {ex.Message}");
            }
        }

        public async Task<Result<AnonymousActivityDto>> TrackCategoryBrowseAsync(BrowseCategoryRequest request)
        {
            try
            {
                var sessionResult = await _sessionRepository.GetByTokenAsync(request.SessionToken ?? "");
                if (sessionResult == null && !string.IsNullOrEmpty(request.SessionToken))
                {
                    return Result<AnonymousActivityDto>.Failure("Session not found");
                }

                var session = sessionResult ?? await CreateTemporarySession(new CreateAnonymousSessionRequest
                {
                    IpAddress = request.IpAddress,
                    UserAgent = request.UserAgent,
                    Country = request.Country,
                    City = request.City,
                    Region = request.Region
                });

                var activityRequest = new TrackActivityRequest
                {
                    SessionToken = session.SessionToken,
                    ActivityType = AnonymousActivityType.CategoryBrowse,
                    CategoryId = request.CategoryId,
                    DwellTimeSeconds = request.DwellTimeSeconds,
                    ReferrerUrl = request.ReferrerUrl,
                    PageUrl = request.PageUrl
                };

                return await TrackActivityAsync(activityRequest);
            }
            catch (Exception ex)
            {
                return Result<AnonymousActivityDto>.Failure($"Failed to track category browse: {ex.Message}");
            }
        }

        public async Task<Result<AnonymousActivityDto>> TrackFilterApplicationAsync(ApplyFilterRequest request)
        {
            try
            {
                var sessionResult = await _sessionRepository.GetByTokenAsync(request.SessionToken ?? "");
                if (sessionResult == null && !string.IsNullOrEmpty(request.SessionToken))
                {
                    return Result<AnonymousActivityDto>.Failure("Session not found");
                }

                var session = sessionResult ?? await CreateTemporarySession(new CreateAnonymousSessionRequest());

                var filterData = System.Text.Json.JsonSerializer.Serialize(new
                {
                    filter_type = request.FilterType,
                    filter_value = request.FilterValue,
                    all_filters = request.AllFilters,
                    search_query = request.SearchQuery
                });

                var activityRequest = new TrackActivityRequest
                {
                    SessionToken = session.SessionToken,
                    ActivityType = AnonymousActivityType.FilterApplied,
                    CategoryId = request.CategoryId,
                    SearchQuery = request.SearchQuery,
                    SearchFilters = filterData,
                    ReferrerUrl = request.ReferrerUrl,
                    PageUrl = request.PageUrl
                };

                return await TrackActivityAsync(activityRequest);
            }
            catch (Exception ex)
            {
                return Result<AnonymousActivityDto>.Failure($"Failed to track filter application: {ex.Message}");
            }
        }

        public async Task<Result<SearchAnalyticsDto>> GetSearchAnalyticsAsync(string sessionToken)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<SearchAnalyticsDto>.Failure("Session not found");
                }

                var searchActivities = await _activityRepository.GetBySessionAndTypeAsync(session.Id, AnonymousActivityType.SearchQuery);
                var categoryActivities = await _activityRepository.GetBySessionAndTypeAsync(session.Id, AnonymousActivityType.CategoryBrowse);

                if (!searchActivities.Any() && !categoryActivities.Any())
                {
                    return Result<SearchAnalyticsDto>.Success(new SearchAnalyticsDto { SessionToken = sessionToken });
                }

                var analytics = new SearchAnalyticsDto
                {
                    SessionToken = sessionToken,
                    TotalSearches = searchActivities.Count(),
                    FirstSearch = searchActivities.Any() ? searchActivities.Min(a => a.CreatedAt) : DateTime.UtcNow,
                    LastSearch = searchActivities.Any() ? searchActivities.Max(a => a.CreatedAt) : DateTime.UtcNow,
                    PopularQueries = searchActivities
                        .Where(a => !string.IsNullOrEmpty(a.SearchQuery))
                        .GroupBy(a => a.SearchQuery)
                        .OrderByDescending(g => g.Count())
                        .Take(10)
                        .Select(g => new PopularSearchDto
                        {
                            Query = g.Key!,
                            SearchCount = g.Count(),
                            LastSearched = g.Max(a => a.CreatedAt),
                            AverageResultsCount = 0 // Could parse from AdditionalData JSON
                        })
                        .ToList(),
                    CategorySearches = categoryActivities
                        .Where(a => a.CategoryId.HasValue)
                        .GroupBy(a => a.CategoryId!.Value)
                        .Select(g => new CategorySearchDto
                        {
                            CategoryId = g.Key,
                            CategoryName = g.First().Category?.Name ?? "Unknown",
                            SearchCount = g.Count(),
                            InterestScore = 0, // Could get from interest repository
                            LastSearched = g.Max(a => a.CreatedAt)
                        })
                        .ToList(),
                    TopSearchTerms = searchActivities
                        .Where(a => !string.IsNullOrEmpty(a.SearchQuery))
                        .SelectMany(a => a.SearchQuery!.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                        .Where(term => term.Length > 2)
                        .GroupBy(term => term.ToLower())
                        .OrderByDescending(g => g.Count())
                        .Take(10)
                        .Select(g => g.Key)
                        .ToList()
                };

                return Result<SearchAnalyticsDto>.Success(analytics);
            }
            catch (Exception ex)
            {
                return Result<SearchAnalyticsDto>.Failure($"Failed to get search analytics: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<PopularSearchDto>>> GetPopularSearchQueriesAsync(int limit = 20, TimeSpan? timeWindow = null)
        {
            try
            {
                // This would need a more sophisticated repository method for global popular queries
                // For now, returning empty list as placeholder
                var popularQueries = new List<PopularSearchDto>();
                return Result<IEnumerable<PopularSearchDto>>.Success(popularQueries);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<PopularSearchDto>>.Failure($"Failed to get popular search queries: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<CategorySearchDto>>> GetCategorySearchStatsAsync(string sessionToken)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<IEnumerable<CategorySearchDto>>.Failure("Session not found");
                }

                var categoryActivities = await _activityRepository.GetBySessionIdAsync(session.Id);
                var categoryStats = categoryActivities
                    .Where(a => a.CategoryId.HasValue)
                    .GroupBy(a => a.CategoryId!.Value)
                    .Select(g => new CategorySearchDto
                    {
                        CategoryId = g.Key,
                        CategoryName = g.First().Category?.Name ?? "Unknown",
                        SearchCount = g.Count(),
                        InterestScore = g.Count() * 1.5m, // Simple interest calculation
                        LastSearched = g.Max(a => a.CreatedAt)
                    })
                    .OrderByDescending(c => c.InterestScore);

                return Result<IEnumerable<CategorySearchDto>>.Success(categoryStats);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<CategorySearchDto>>.Failure($"Failed to get category search stats: {ex.Message}");
            }
        }

        private async Task<AnonymousSession> CreateTemporarySession(CreateAnonymousSessionRequest request)
        {
            var sessionToken = $"anon_{Guid.NewGuid():N}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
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
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "anonymous_system"
            };

            return await _sessionRepository.CreateAsync(session);
        }
    }
}