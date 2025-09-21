using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Application.Features.Recommendations.Mapping;
using Makitii.Application.Features.AnonymousTracking.Services;
using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Recommendations.Services
{
    public class CollaborativeFilteringService : ICollaborativeFilteringService
    {
        private readonly IAnonymousSessionRepository _sessionRepository;
        private readonly IAnonymousActivityRepository _activityRepository;
        private readonly IAnonymousInterestRepository _interestRepository;
        private readonly IAdRepository _adRepository;
        private readonly ILogger<CollaborativeFilteringService> _logger;

        public CollaborativeFilteringService(
            IAnonymousSessionRepository sessionRepository,
            IAnonymousActivityRepository activityRepository,
            IAnonymousInterestRepository interestRepository,
            IAdRepository adRepository,
            ILogger<CollaborativeFilteringService> logger)
        {
            _sessionRepository = sessionRepository;
            _activityRepository = activityRepository;
            _interestRepository = interestRepository;
            _adRepository = adRepository;
            _logger = logger;
        }

        public async Task<Result<List<RecommendationDto>>> GetUserBasedRecommendationsAsync(string sessionToken, int limit = 10)
        {
            try
            {
                _logger.LogInformation("Getting user-based collaborative filtering recommendations for session: {SessionToken}", sessionToken);

                // Find similar users
                var similarUsersResult = await FindSimilarUsersAsync(sessionToken, 20);
                if (!similarUsersResult.IsSuccess || !similarUsersResult.Value.Any())
                {
                    _logger.LogWarning("No similar users found for session: {SessionToken}", sessionToken);
                    return Result<List<RecommendationDto>>.Success(new List<RecommendationDto>());
                }

                // Get current user's viewed ads to exclude them
                var currentSession = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (currentSession == null)
                {
                    return Result<List<RecommendationDto>>.Failure("Session not found");
                }

                var userViewedAds = await _activityRepository.GetBySessionAndTypeAsync(currentSession.Id, AnonymousActivityType.AdView);
                var excludeAdIds = userViewedAds.Where(a => a.AdId.HasValue).Select(a => a.AdId!.Value).ToHashSet();

                // Collect recommended ads from similar users
                var candidateAds = new Dictionary<Guid, decimal>(); // AdId -> WeightedScore

                foreach (var similarUser in similarUsersResult.Value.Take(10)) // Top 10 similar users
                {
                    var similarSession = await _sessionRepository.GetByTokenAsync(similarUser.SimilarSessionToken);
                    if (similarSession == null) continue;

                    // Get ads viewed by similar user
                    var similarUserAds = await _activityRepository.GetBySessionAndTypeAsync(similarSession.Id, AnonymousActivityType.AdView);
                    
                    foreach (var activity in similarUserAds.Where(a => a.AdId.HasValue && !excludeAdIds.Contains(a.AdId!.Value)))
                    {
                        var adId = activity.AdId!.Value;
                        var score = similarUser.SimilarityScore;
                        
                        // Weight by dwell time if available
                        if (activity.DwellTimeSeconds.HasValue && activity.DwellTimeSeconds > 0)
                        {
                            score *= Math.Min(activity.DwellTimeSeconds.Value / 60.0m, 3.0m); // Max 3x boost for 60+ seconds
                        }

                        candidateAds[adId] = candidateAds.GetValueOrDefault(adId, 0) + score;
                    }
                }

                // Get top recommended ads
                var topAdIds = candidateAds
                    .OrderByDescending(kvp => kvp.Value)
                    .Take(limit * 2) // Get more to account for inactive/deleted ads
                    .Select(kvp => kvp.Key)
                    .ToList();

                var recommendations = new List<RecommendationDto>();
                foreach (var adId in topAdIds)
                {
                    var ad = await _adRepository.GetByIdWithDetailsAsync(adId);
                    if (ad != null && ad.Status == AdStatus.Approved && recommendations.Count < limit)
                    {
                        recommendations.Add(new RecommendationDto
                        {
                            Ad = ad.ToAdDto(),
                            Score = candidateAds[adId],
                            Reason = RecommendationReason.SimilarUsers,
                            ReasonText = "Users with similar interests also viewed this",
                            Metadata = new Dictionary<string, object>
                            {
                                { "similarity_score", candidateAds[adId] },
                                { "algorithm", "user_based_collaborative_filtering" },
                                { "similar_users_count", similarUsersResult.Value.Count }
                            }
                        });
                    }
                }

                _logger.LogInformation("Generated {Count} user-based recommendations for session: {SessionToken}", 
                    recommendations.Count, sessionToken);

                return Result<List<RecommendationDto>>.Success(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating user-based recommendations for session: {SessionToken}", sessionToken);
                return Result<List<RecommendationDto>>.Failure($"Failed to generate user-based recommendations: {ex.Message}");
            }
        }

        public async Task<Result<List<SimilarUserRecommendationDto>>> FindSimilarUsersAsync(string sessionToken, int limit = 20)
        {
            try
            {
                var currentSession = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (currentSession == null)
                {
                    return Result<List<SimilarUserRecommendationDto>>.Failure("Session not found");
                }

                // Get current user's interests
                var userInterests = await _interestRepository.GetBySessionIdAsync(currentSession.Id);
                if (!userInterests.Any())
                {
                    return Result<List<SimilarUserRecommendationDto>>.Success(new List<SimilarUserRecommendationDto>());
                }

                var userCategoryIds = userInterests.Select(i => i.CategoryId).ToHashSet();
                var candidateUsers = new Dictionary<string, SimilarUserData>();

                // Find users with overlapping category interests
                foreach (var interest in userInterests.Take(10)) // Top 10 user interests
                {
                    var similarInterests = await _interestRepository.GetTopInterestsByCategoryAsync(interest.CategoryId, limit * 3);
                    
                    foreach (var similarInterest in similarInterests.Where(i => i.AnonymousSessionId != currentSession.Id))
                    {
                        var sessionToken2 = similarInterest.AnonymousSession?.SessionToken;
                        if (string.IsNullOrEmpty(sessionToken2)) continue;

                        if (!candidateUsers.ContainsKey(sessionToken2))
                        {
                            candidateUsers[sessionToken2] = new SimilarUserData
                            {
                                SessionToken = sessionToken2,
                                SharedCategories = new HashSet<Guid>(),
                                TotalScore = 0
                            };
                        }

                        candidateUsers[sessionToken2].SharedCategories.Add(interest.CategoryId);
                        candidateUsers[sessionToken2].TotalScore += interest.InterestScore * similarInterest.InterestScore;
                    }
                }

                // Calculate similarity scores and create DTOs
                var similarUsers = new List<SimilarUserRecommendationDto>();
                
                foreach (var candidate in candidateUsers.Values.Where(c => c.SharedCategories.Count > 0))
                {
                    // Calculate Jaccard similarity for shared categories
                    var candidateSession = await _sessionRepository.GetByTokenAsync(candidate.SessionToken);
                    if (candidateSession == null) continue;

                    var candidateInterests = await _interestRepository.GetBySessionIdAsync(candidateSession.Id);
                    var candidateCategoryIds = candidateInterests.Select(i => i.CategoryId).ToHashSet();

                    var intersection = userCategoryIds.Intersect(candidateCategoryIds).Count();
                    var union = userCategoryIds.Union(candidateCategoryIds).Count();
                    var jaccardSimilarity = union > 0 ? (decimal)intersection / union : 0;

                    // Combine Jaccard similarity with interest score similarity
                    var finalScore = (jaccardSimilarity * 0.6m) + (candidate.TotalScore * 0.4m / Math.Max(userInterests.Count(), candidateInterests.Count()));

                    if (finalScore > 0.1m) // Minimum similarity threshold
                    {
                        similarUsers.Add(new SimilarUserRecommendationDto
                        {
                            SimilarSessionToken = candidate.SessionToken,
                            SimilarityScore = finalScore,
                            SharedCategoryIds = candidate.SharedCategories.ToList()
                        });
                    }
                }

                var result = similarUsers
                    .OrderByDescending(u => u.SimilarityScore)
                    .Take(limit)
                    .ToList();

                return Result<List<SimilarUserRecommendationDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error finding similar users for session: {SessionToken}", sessionToken);
                return Result<List<SimilarUserRecommendationDto>>.Failure($"Failed to find similar users: {ex.Message}");
            }
        }

        public async Task<Result<Dictionary<string, decimal>>> CalculateUserSimilarityScoresAsync(string sessionToken, List<string> candidateTokens)
        {
            try
            {
                var similarities = new Dictionary<string, decimal>();
                
                var currentSession = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (currentSession == null)
                {
                    return Result<Dictionary<string, decimal>>.Failure("Session not found");
                }

                var userInterests = await _interestRepository.GetBySessionIdAsync(currentSession.Id);
                var userCategoryScores = userInterests.ToDictionary(i => i.CategoryId, i => i.InterestScore);

                foreach (var candidateToken in candidateTokens)
                {
                    var candidateSession = await _sessionRepository.GetByTokenAsync(candidateToken);
                    if (candidateSession == null) continue;

                    var candidateInterests = await _interestRepository.GetBySessionIdAsync(candidateSession.Id);
                    var candidateScores = candidateInterests.ToDictionary(i => i.CategoryId, i => i.InterestScore);

                    // Calculate cosine similarity
                    var similarity = CalculateCosineSimilarity(userCategoryScores, candidateScores);
                    similarities[candidateToken] = similarity;
                }

                return Result<Dictionary<string, decimal>>.Success(similarities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating user similarity scores");
                return Result<Dictionary<string, decimal>>.Failure($"Failed to calculate similarity scores: {ex.Message}");
            }
        }

        public async Task<Result<List<RecommendationDto>>> GetItemBasedRecommendationsAsync(string sessionToken, int limit = 10)
        {
            try
            {
                var currentSession = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (currentSession == null)
                {
                    return Result<List<RecommendationDto>>.Failure("Session not found");
                }

                // Get user's viewed ads
                var userViewedAds = await _activityRepository.GetBySessionAndTypeAsync(currentSession.Id, AnonymousActivityType.AdView);
                if (!userViewedAds.Any())
                {
                    return Result<List<RecommendationDto>>.Success(new List<RecommendationDto>());
                }

                var recommendations = new List<RecommendationDto>();
                var processedAds = new HashSet<Guid>();

                // For each viewed ad, find similar ads
                foreach (var viewedAd in userViewedAds.Where(a => a.AdId.HasValue).Take(10))
                {
                    var sourceAdId = viewedAd.AdId!.Value;
                    if (processedAds.Contains(sourceAdId)) continue;
                    processedAds.Add(sourceAdId);

                    var sourceAd = await _adRepository.GetByIdAsync(sourceAdId);
                    if (sourceAd == null || sourceAd.Status != AdStatus.Approved) continue;

                    // Find ads in the same category
                    var similarAds = await _adRepository.GetByCategoryIdAsync(sourceAd.CategoryId);
                    var candidateAdIds = similarAds
                        .Where(a => a.Id != sourceAdId && a.Status == AdStatus.Approved && !processedAds.Contains(a.Id))
                        .Select(a => a.Id)
                        .Take(20)
                        .ToList();

                    if (candidateAdIds.Any())
                    {
                        var similarityScores = await CalculateItemSimilarityScoresAsync(sourceAdId, candidateAdIds);
                        if (similarityScores.IsSuccess)
                        {
                            foreach (var score in similarityScores.Value.OrderByDescending(kvp => kvp.Value).Take(3))
                            {
                                var similarAd = await _adRepository.GetByIdWithDetailsAsync(score.Key);
                                if (similarAd != null && recommendations.Count < limit)
                                {
                                    recommendations.Add(new RecommendationDto
                                    {
                                        Ad = similarAd.ToAdDto(),
                                        Score = score.Value,
                                        Reason = RecommendationReason.SimilarAds,
                                        ReasonText = $"Similar to '{sourceAd.Title}'",
                                        Metadata = new Dictionary<string, object>
                                        {
                                            { "source_ad_id", sourceAdId },
                                            { "similarity_score", score.Value },
                                            { "algorithm", "item_based_collaborative_filtering" }
                                        }
                                    });
                                }
                            }
                        }
                    }
                }

                return Result<List<RecommendationDto>>.Success(recommendations.Take(limit).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating item-based recommendations for session: {SessionToken}", sessionToken);
                return Result<List<RecommendationDto>>.Failure($"Failed to generate item-based recommendations: {ex.Message}");
            }
        }

        public async Task<Result<Dictionary<Guid, decimal>>> CalculateItemSimilarityScoresAsync(Guid adId, List<Guid> candidateAdIds)
        {
            try
            {
                var similarities = new Dictionary<Guid, decimal>();
                
                // Get users who viewed the source ad
                var sourceAdViewers = await _activityRepository.GetSimilarUserActivitiesAsync(Guid.NewGuid(), 100);
                var sourceViewerSessions = sourceAdViewers
                    .Where(a => a.AdId == adId && a.ActivityType == AnonymousActivityType.AdView)
                    .Select(a => a.AnonymousSessionId)
                    .ToHashSet();

                if (!sourceViewerSessions.Any())
                {
                    return Result<Dictionary<Guid, decimal>>.Success(similarities);
                }

                foreach (var candidateAdId in candidateAdIds)
                {
                    // Get users who viewed the candidate ad
                    var candidateAdViewers = await _activityRepository.GetSimilarUserActivitiesAsync(Guid.NewGuid(), 100);
                    var candidateViewerSessions = candidateAdViewers
                        .Where(a => a.AdId == candidateAdId && a.ActivityType == AnonymousActivityType.AdView)
                        .Select(a => a.AnonymousSessionId)
                        .ToHashSet();

                    if (candidateViewerSessions.Any())
                    {
                        // Calculate Jaccard similarity
                        var intersection = sourceViewerSessions.Intersect(candidateViewerSessions).Count();
                        var union = sourceViewerSessions.Union(candidateViewerSessions).Count();
                        var similarity = union > 0 ? (decimal)intersection / union : 0;

                        if (similarity > 0)
                        {
                            similarities[candidateAdId] = similarity;
                        }
                    }
                }

                return Result<Dictionary<Guid, decimal>>.Success(similarities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating item similarity scores for ad: {AdId}", adId);
                return Result<Dictionary<Guid, decimal>>.Failure($"Failed to calculate item similarity: {ex.Message}");
            }
        }

        private static decimal CalculateCosineSimilarity(Dictionary<Guid, decimal> vector1, Dictionary<Guid, decimal> vector2)
        {
            var commonKeys = vector1.Keys.Intersect(vector2.Keys).ToList();
            if (!commonKeys.Any()) return 0;

            var dotProduct = commonKeys.Sum(key => vector1[key] * vector2[key]);
            var magnitude1 = (decimal)Math.Sqrt((double)vector1.Values.Sum(v => v * v));
            var magnitude2 = (decimal)Math.Sqrt((double)vector2.Values.Sum(v => v * v));

            return magnitude1 * magnitude2 == 0 ? 0 : dotProduct / (magnitude1 * magnitude2);
        }

        private class SimilarUserData
        {
            public string SessionToken { get; set; } = string.Empty;
            public HashSet<Guid> SharedCategories { get; set; } = new();
            public decimal TotalScore { get; set; }
        }
    }
}