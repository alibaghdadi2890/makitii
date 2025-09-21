using Microsoft.Extensions.Logging;
using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Application.Features.AnonymousTracking.Services;
using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Domain.Common;
using System.Diagnostics;

namespace Makitii.Application.Features.Recommendations.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly ICollaborativeFilteringService _collaborativeFilteringService;
        private readonly IContentBasedFilteringService _contentBasedFilteringService;
        private readonly ILocationBasedFilteringService _locationBasedFilteringService;
        private readonly IRecommendationScoringService _scoringService;
        private readonly IRecommendationCacheService _cacheService;
        private readonly IRecommendationABTestingService _abTestingService;
        private readonly IAnonymousSessionService _sessionService;
        private readonly IAnonymousInterestService _interestService;
        private readonly ILogger<RecommendationService> _logger;

        public RecommendationService(
            ICollaborativeFilteringService collaborativeFilteringService,
            IContentBasedFilteringService contentBasedFilteringService,
            ILocationBasedFilteringService locationBasedFilteringService,
            IRecommendationScoringService scoringService,
            IRecommendationCacheService cacheService,
            IRecommendationABTestingService abTestingService,
            IAnonymousSessionService sessionService,
            IAnonymousInterestService interestService,
            ILogger<RecommendationService> logger)
        {
            _collaborativeFilteringService = collaborativeFilteringService;
            _contentBasedFilteringService = contentBasedFilteringService;
            _locationBasedFilteringService = locationBasedFilteringService;
            _scoringService = scoringService;
            _cacheService = cacheService;
            _abTestingService = abTestingService;
            _sessionService = sessionService;
            _interestService = interestService;
            _logger = logger;
        }

        public async Task<Result<RecommendationResponse>> GetRecommendationsAsync(RecommendationRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                _logger.LogInformation("Getting recommendations for session: {SessionToken}, type: {Type}, limit: {Limit}", 
                    request.SessionToken ?? "anonymous", request.Type, request.Limit);

                // Get A/B test assignments and apply configuration
                var originalRequest = request;
                if (!string.IsNullOrEmpty(request.SessionToken))
                {
                    var testAssignments = await _abTestingService.GetActiveTestAssignmentsAsync(request.SessionToken);
                    if (testAssignments.IsSuccess && testAssignments.Value.Any())
                    {
                        var configResult = await _abTestingService.ApplyTestConfigurationAsync(request, testAssignments.Value);
                        if (configResult.IsSuccess)
                        {
                            request = configResult.Value;
                            _logger.LogInformation("Applied A/B test configuration for session: {SessionToken}, tests: {TestCount}", 
                                request.SessionToken, testAssignments.Value.Count);
                        }
                    }
                }

                // Check cache first (using modified request with A/B test config)
                var cacheResult = await _cacheService.GetCachedRecommendationsAsync(request);
                if (cacheResult.IsSuccess && cacheResult.Value != null)
                {
                    _logger.LogInformation("Returning cached recommendations for session: {SessionToken}", request.SessionToken ?? "anonymous");
                    
                    // Record A/B test event for cached results
                    if (!string.IsNullOrEmpty(request.SessionToken))
                    {
                        await RecordRecommendationShownEventAsync(request.SessionToken, cacheResult.Value.Recommendations);
                    }
                    
                    return Result<RecommendationResponse>.Success(cacheResult.Value);
                }

                // Ensure we have a valid session if session token is provided
                if (!string.IsNullOrEmpty(request.SessionToken))
                {
                    var sessionResult = await _sessionService.GetOrCreateSessionAsync(request.SessionToken);
                    if (!sessionResult.IsSuccess)
                    {
                        return Result<RecommendationResponse>.Failure($"Failed to get or create session: {sessionResult.Error}");
                    }
                }

                var recommendations = new List<RecommendationDto>();
                var algorithmsUsed = new List<string>();
                var reasonBreakdown = new Dictionary<RecommendationReason, int>();

                // Apply different recommendation strategies based on type
                switch (request.Type)
                {
                    case RecommendationType.Collaborative:
                        recommendations = await GetCollaborativeRecommendationsAsync(request);
                        algorithmsUsed.Add("collaborative_filtering");
                        break;

                    case RecommendationType.ContentBased:
                        recommendations = await GetContentBasedRecommendationsAsync(request);
                        algorithmsUsed.Add("content_based_filtering");
                        break;

                    case RecommendationType.LocationBased:
                        recommendations = await GetLocationBasedRecommendationsAsync(request);
                        algorithmsUsed.Add("location_based_filtering");
                        break;

                    case RecommendationType.CategoryBased:
                        recommendations = await GetCategoryBasedRecommendationsAsync(request);
                        algorithmsUsed.Add("category_based_filtering");
                        break;

                    case RecommendationType.Popular:
                        recommendations = await GetPopularRecommendationsAsync(request);
                        algorithmsUsed.Add("popularity_based");
                        break;

                    case RecommendationType.Mixed:
                    default:
                        recommendations = await GetMixedRecommendationsAsync(request);
                        algorithmsUsed.AddRange(new[] { "collaborative", "content_based", "location_based", "category_based" });
                        break;
                }

                // Apply filters
                recommendations = ApplyFilters(recommendations, request);

                // Final scoring and ranking
                if (!string.IsNullOrEmpty(request.SessionToken))
                {
                    var scoringResult = await _scoringService.ScoreAndRankRecommendationsAsync(recommendations, request.SessionToken);
                    if (scoringResult.IsSuccess)
                    {
                        recommendations = scoringResult.Value;
                    }
                }

                // Calculate reason breakdown
                foreach (var rec in recommendations)
                {
                    reasonBreakdown[rec.Reason] = reasonBreakdown.GetValueOrDefault(rec.Reason, 0) + 1;
                }

                // Build user profile summary
                UserProfileSummary? userProfile = null;
                if (!string.IsNullOrEmpty(request.SessionToken))
                {
                    var profileResult = await BuildUserProfileSummaryAsync(request.SessionToken);
                    if (profileResult.IsSuccess)
                    {
                        userProfile = profileResult.Value;
                    }
                }

                stopwatch.Stop();

                var response = new RecommendationResponse
                {
                    SessionToken = request.SessionToken ?? string.Empty,
                    Recommendations = recommendations.Take(request.Limit).ToList(),
                    Metadata = new RecommendationMetadata
                    {
                        TotalCandidates = recommendations.Count,
                        ReasonBreakdown = reasonBreakdown,
                        AlgorithmsUsed = algorithmsUsed,
                        ScoreDistribution = CalculateScoreDistribution(recommendations),
                        UserProfile = userProfile
                    },
                    GenerationTime = stopwatch.Elapsed
                };

                _logger.LogInformation("Generated {Count} recommendations in {ElapsedMs}ms for session: {SessionToken}", 
                    response.Recommendations.Count, stopwatch.ElapsedMilliseconds, request.SessionToken ?? "anonymous");

                // Cache the response
                await _cacheService.SetCachedRecommendationsAsync(request, response);

                // Record A/B test event for fresh recommendations
                if (!string.IsNullOrEmpty(request.SessionToken))
                {
                    await RecordRecommendationShownEventAsync(request.SessionToken, response.Recommendations);
                }

                return Result<RecommendationResponse>.Success(response);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error generating recommendations for session: {SessionToken}", request.SessionToken);
                return Result<RecommendationResponse>.Failure($"Failed to generate recommendations: {ex.Message}");
            }
        }

        public async Task<Result<List<RecommendationDto>>> GetSimilarAdsAsync(Guid adId, int limit = 10)
        {
            try
            {
                _logger.LogInformation("Getting similar ads for ad: {AdId}, limit: {Limit}", adId, limit);

                // Check cache first
                var cacheResult = await _cacheService.GetCachedSimilarAdsAsync(adId, limit);
                if (cacheResult.IsSuccess && cacheResult.Value != null)
                {
                    _logger.LogInformation("Returning cached similar ads for ad: {AdId}", adId);
                    return Result<List<RecommendationDto>>.Success(cacheResult.Value);
                }

                var result = await _contentBasedFilteringService.GetSimilarAdsAsync(adId, limit);
                if (result.IsSuccess)
                {
                    _logger.LogInformation("Found {Count} similar ads for ad: {AdId}", result.Value.Count, adId);
                    
                    // Cache the results
                    await _cacheService.SetCachedSimilarAdsAsync(adId, limit, result.Value);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting similar ads for ad: {AdId}", adId);
                return Result<List<RecommendationDto>>.Failure($"Failed to get similar ads: {ex.Message}");
            }
        }

        public async Task<Result<List<RecommendationDto>>> GetRecommendationsByLocationAsync(
            decimal latitude, 
            decimal longitude, 
            int radiusKm = 25, 
            int limit = 10)
        {
            try
            {
                _logger.LogInformation("Getting recommendations by location: {Lat}, {Lng}, radius: {Radius}km, limit: {Limit}", 
                    latitude, longitude, radiusKm, limit);

                return await _locationBasedFilteringService.GetNearbyAdsAsync(latitude, longitude, radiusKm, limit);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recommendations by location: {Lat}, {Lng}", latitude, longitude);
                return Result<List<RecommendationDto>>.Failure($"Failed to get location-based recommendations: {ex.Message}");
            }
        }

        private async Task<List<RecommendationDto>> GetCollaborativeRecommendationsAsync(RecommendationRequest request)
        {
            if (string.IsNullOrEmpty(request.SessionToken))
            {
                return new List<RecommendationDto>();
            }

            var userBasedResult = await _collaborativeFilteringService.GetUserBasedRecommendationsAsync(
                request.SessionToken, request.Limit);
            
            if (userBasedResult.IsSuccess)
            {
                return userBasedResult.Value;
            }

            // Fallback to item-based if user-based fails
            var itemBasedResult = await _collaborativeFilteringService.GetItemBasedRecommendationsAsync(
                request.SessionToken, request.Limit);
            
            return itemBasedResult.IsSuccess ? itemBasedResult.Value : new List<RecommendationDto>();
        }

        private async Task<List<RecommendationDto>> GetContentBasedRecommendationsAsync(RecommendationRequest request)
        {
            if (string.IsNullOrEmpty(request.SessionToken))
            {
                return new List<RecommendationDto>();
            }

            var result = await _contentBasedFilteringService.GetContentBasedRecommendationsAsync(
                request.SessionToken, request.Limit);
            
            return result.IsSuccess ? result.Value : new List<RecommendationDto>();
        }

        private async Task<List<RecommendationDto>> GetLocationBasedRecommendationsAsync(RecommendationRequest request)
        {
            if (string.IsNullOrEmpty(request.SessionToken))
            {
                return new List<RecommendationDto>();
            }

            var result = await _locationBasedFilteringService.GetLocationBasedRecommendationsAsync(
                request.SessionToken, request.Location, 50, request.Limit);
            
            return result.IsSuccess ? result.Value : new List<RecommendationDto>();
        }

        private async Task<List<RecommendationDto>> GetCategoryBasedRecommendationsAsync(RecommendationRequest request)
        {
            if (string.IsNullOrEmpty(request.SessionToken))
            {
                return new List<RecommendationDto>();
            }

            var result = await _contentBasedFilteringService.GetCategoryBasedRecommendationsAsync(
                request.SessionToken, request.CategoryId, request.Limit);
            
            return result.IsSuccess ? result.Value : new List<RecommendationDto>();
        }

        private async Task<List<RecommendationDto>> GetPopularRecommendationsAsync(RecommendationRequest request)
        {
            // This would typically get popular ads from a repository or cache
            // For now, return empty list - could be implemented later
            await Task.CompletedTask;
            return new List<RecommendationDto>();
        }

        private async Task<List<RecommendationDto>> GetMixedRecommendationsAsync(RecommendationRequest request)
        {
            var allRecommendations = new List<RecommendationDto>();
            var targetPerAlgorithm = Math.Max(1, request.Limit / 3); // Divide among main algorithms

            // Get recommendations from each algorithm
            var collaborativeTask = GetCollaborativeRecommendationsAsync(request);
            var contentBasedTask = GetContentBasedRecommendationsAsync(request);
            var locationBasedTask = GetLocationBasedRecommendationsAsync(request);

            await Task.WhenAll(collaborativeTask, contentBasedTask, locationBasedTask);

            // Combine results with diversity
            var seenAdIds = new HashSet<Guid>();
            
            // Add collaborative recommendations first (usually most relevant)
            foreach (var rec in collaborativeTask.Result.Take(targetPerAlgorithm))
            {
                if (seenAdIds.Add(rec.Ad.Id))
                {
                    allRecommendations.Add(rec);
                }
            }

            // Add content-based recommendations
            foreach (var rec in contentBasedTask.Result.Take(targetPerAlgorithm))
            {
                if (seenAdIds.Add(rec.Ad.Id) && allRecommendations.Count < request.Limit)
                {
                    allRecommendations.Add(rec);
                }
            }

            // Add location-based recommendations
            foreach (var rec in locationBasedTask.Result.Take(targetPerAlgorithm))
            {
                if (seenAdIds.Add(rec.Ad.Id) && allRecommendations.Count < request.Limit)
                {
                    allRecommendations.Add(rec);
                }
            }

            // Fill remaining slots with any remaining recommendations
            var remainingSlots = request.Limit - allRecommendations.Count;
            if (remainingSlots > 0)
            {
                var allRemaining = collaborativeTask.Result
                    .Concat(contentBasedTask.Result)
                    .Concat(locationBasedTask.Result)
                    .Where(r => !seenAdIds.Contains(r.Ad.Id))
                    .OrderByDescending(r => r.Score)
                    .Take(remainingSlots);

                allRecommendations.AddRange(allRemaining);
            }

            return allRecommendations;
        }

        private static List<RecommendationDto> ApplyFilters(List<RecommendationDto> recommendations, RecommendationRequest request)
        {
            var filtered = recommendations.AsEnumerable();

            // Category filter
            if (request.CategoryId.HasValue)
            {
                filtered = filtered.Where(r => r.Ad.CategoryId == request.CategoryId.Value);
            }

            // Price range filter
            if (request.MinPrice.HasValue)
            {
                filtered = filtered.Where(r => !r.Ad.Price.HasValue || r.Ad.Price.Value >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                filtered = filtered.Where(r => !r.Ad.Price.HasValue || r.Ad.Price.Value <= request.MaxPrice.Value);
            }

            // Exclude specific ads
            if (request.ExcludeAdIds?.Any() == true)
            {
                var excludeSet = request.ExcludeAdIds.ToHashSet();
                filtered = filtered.Where(r => !excludeSet.Contains(r.Ad.Id));
            }

            return filtered.ToList();
        }

        private async Task<Result<UserProfileSummary>> BuildUserProfileSummaryAsync(string sessionToken)
        {
            try
            {
                var sessionResult = await _sessionService.GetSessionAsync(sessionToken);
                if (!sessionResult.IsSuccess || sessionResult.Value == null)
                {
                    return Result<UserProfileSummary>.Failure("Session not found");
                }

                var session = sessionResult.Value;
                var interestsResult = await _interestService.GetTopInterestsAsync(sessionToken, 10);
                
                var profile = new UserProfileSummary
                {
                    Location = session.City ?? session.Country,
                    LastActivity = session.LastActivityAt,
                    TotalActivities = 0, // Activities count not available in DTO
                    TopCategories = interestsResult.IsSuccess ? interestsResult.Value.Count() : 0,
                    InterestCategories = interestsResult.IsSuccess 
                        ? interestsResult.Value.Take(5).Select(i => i.CategoryName ?? "Unknown").ToList()
                        : new List<string>(),
                    EngagementScore = CalculateEngagementScore(session)
                };

                return Result<UserProfileSummary>.Success(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error building user profile summary for session: {SessionToken}", sessionToken);
                return Result<UserProfileSummary>.Failure($"Failed to build user profile: {ex.Message}");
            }
        }

        private static decimal CalculateEngagementScore(AnonymousSessionDto session)
        {
            // Simple engagement score based on last activity recency
            var daysSinceLastActivity = (DateTime.UtcNow - session.LastActivityAt).TotalDays;
            
            // Score decreases with time since last activity
            if (daysSinceLastActivity <= 1) return 1.0m;      // Very active
            if (daysSinceLastActivity <= 7) return 0.8m;      // Active
            if (daysSinceLastActivity <= 30) return 0.5m;     // Moderately active
            if (daysSinceLastActivity <= 90) return 0.3m;     // Less active
            
            return 0.1m; // Inactive
        }

        private static Dictionary<string, decimal> CalculateScoreDistribution(List<RecommendationDto> recommendations)
        {
            if (!recommendations.Any())
                return new Dictionary<string, decimal>();

            var scores = recommendations.Select(r => r.Score).ToList();
            return new Dictionary<string, decimal>
            {
                { "min", scores.Min() },
                { "max", scores.Max() },
                { "avg", scores.Average() },
                { "median", CalculateMedian(scores) }
            };
        }

        private static decimal CalculateMedian(List<decimal> scores)
        {
            var sorted = scores.OrderBy(x => x).ToList();
            var count = sorted.Count;
            
            if (count % 2 == 0)
            {
                return (sorted[count / 2 - 1] + sorted[count / 2]) / 2m;
            }
            
            return sorted[count / 2];
        }

        private async Task RecordRecommendationShownEventAsync(string sessionToken, List<RecommendationDto> recommendations)
        {
            try
            {
                // Get active test assignments to know which tests to record events for
                var testAssignments = await _abTestingService.GetActiveTestAssignmentsAsync(sessionToken);
                if (!testAssignments.IsSuccess || !testAssignments.Value.Any(a => a.IsInTest))
                {
                    return; // No active tests
                }

                foreach (var assignment in testAssignments.Value.Where(a => a.IsInTest))
                {
                    var eventData = new TestEventData
                    {
                        TestId = assignment.TestId,
                        VariantId = assignment.VariantId,
                        SessionToken = sessionToken,
                        EventType = "recommendation_shown",
                        Properties = new Dictionary<string, object>
                        {
                            { "recommendation_count", recommendations.Count },
                            { "recommendation_ids", recommendations.Select(r => r.Ad.Id).ToList() },
                            { "recommendation_scores", recommendations.Select(r => r.Score).ToList() }
                        }
                    };

                    await _abTestingService.RecordTestEventAsync(eventData);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to record A/B test event for session: {SessionToken}", sessionToken);
                // Don't throw - this is non-critical functionality
            }
        }
    }
}