using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Application.Features.AnonymousTracking.Services;
using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Recommendations.Services
{
    public class RecommendationScoringService : IRecommendationScoringService
    {
        private readonly IAnonymousSessionRepository _sessionRepository;
        private readonly IAnonymousActivityRepository _activityRepository;
        private readonly IAnonymousInterestRepository _interestRepository;
        private readonly IAdRepository _adRepository;
        private readonly ILocationBasedFilteringService _locationService;
        private readonly ILogger<RecommendationScoringService> _logger;

        public RecommendationScoringService(
            IAnonymousSessionRepository sessionRepository,
            IAnonymousActivityRepository activityRepository,
            IAnonymousInterestRepository interestRepository,
            IAdRepository adRepository,
            ILocationBasedFilteringService locationService,
            ILogger<RecommendationScoringService> logger)
        {
            _sessionRepository = sessionRepository;
            _activityRepository = activityRepository;
            _interestRepository = interestRepository;
            _adRepository = adRepository;
            _locationService = locationService;
            _logger = logger;
        }

        public async Task<Result<List<RecommendationDto>>> ScoreAndRankRecommendationsAsync(
            List<RecommendationDto> recommendations, 
            string? sessionToken = null)
        {
            try
            {
                _logger.LogInformation("Scoring and ranking {Count} recommendations for session: {SessionToken}", 
                    recommendations.Count, sessionToken ?? "anonymous");

                var scoredRecommendations = new List<RecommendationDto>();

                foreach (var recommendation in recommendations)
                {
                    var enhancedRecommendation = await EnhanceRecommendationScoreAsync(recommendation, sessionToken);
                    if (enhancedRecommendation.IsSuccess)
                    {
                        scoredRecommendations.Add(enhancedRecommendation.Value);
                    }
                }

                // Final ranking with diversification
                var rankedRecommendations = ApplyDiversificationAndRanking(scoredRecommendations);

                _logger.LogInformation("Completed scoring and ranking, returning {Count} recommendations", rankedRecommendations.Count);

                return Result<List<RecommendationDto>>.Success(rankedRecommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scoring and ranking recommendations");
                return Result<List<RecommendationDto>>.Failure($"Failed to score recommendations: {ex.Message}");
            }
        }

        public async Task<Result<decimal>> CalculateUserInterestScoreAsync(string sessionToken, Guid adId)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<decimal>.Success(0);
                }

                var ad = await _adRepository.GetByIdAsync(adId);
                if (ad == null)
                {
                    return Result<decimal>.Success(0);
                }

                // Get user's interest in the ad's category
                var interest = await _interestRepository.GetBySessionAndCategoryAsync(session.Id, ad.CategoryId);
                if (interest == null)
                {
                    return Result<decimal>.Success(0);
                }

                // Normalize interest score (assuming typical range is 1-100)
                var normalizedScore = Math.Min(1m, interest.InterestScore / 100m);

                return Result<decimal>.Success(normalizedScore);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating user interest score for ad: {AdId}", adId);
                return Result<decimal>.Failure($"Failed to calculate user interest score: {ex.Message}");
            }
        }

        public Task<Result<decimal>> CalculateLocationRelevanceScoreAsync(string? userLocation, string? adLocation)
        {
            try
            {
                if (string.IsNullOrEmpty(userLocation) || string.IsNullOrEmpty(adLocation))
                {
                    return Task.FromResult(Result<decimal>.Success(0.5m)); // Neutral score for missing location data
                }

                // Simple string-based location matching
                // In a real implementation, you might use geolocation APIs for distance calculation
                var locationScore = 0m;

                if (string.Equals(userLocation, adLocation, StringComparison.OrdinalIgnoreCase))
                {
                    locationScore = 1.0m; // Exact match
                }
                else if (userLocation.Contains(adLocation, StringComparison.OrdinalIgnoreCase) ||
                         adLocation.Contains(userLocation, StringComparison.OrdinalIgnoreCase))
                {
                    locationScore = 0.7m; // Partial match
                }
                else
                {
                    locationScore = 0.3m; // Different locations
                }

                return Task.FromResult(Result<decimal>.Success(locationScore));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating location relevance score");
                return Task.FromResult(Result<decimal>.Failure($"Failed to calculate location relevance: {ex.Message}"));
            }
        }

        public async Task<Result<decimal>> CalculatePopularityScoreAsync(Guid adId, TimeSpan? timeWindow = null)
        {
            try
            {
                var popularAds = await _activityRepository.GetPopularAdsAsync(timeWindow, 100);
                if (popularAds == null || !popularAds.Any())
                {
                    return Result<decimal>.Success(0);
                }
                if (!popularAds.ContainsKey(adId))
                {
                    return Result<decimal>.Success(0);
                }

                var adViewCount = popularAds[adId];
                var maxViewCount = popularAds.Values.DefaultIfEmpty(1).Max();

                // Normalize popularity score
                var popularityScore = maxViewCount > 0 ? (decimal)adViewCount / maxViewCount : 0;

                return Result<decimal>.Success(popularityScore);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating popularity score for ad: {AdId}", adId);
                return Result<decimal>.Failure($"Failed to calculate popularity score: {ex.Message}");
            }
        }

        public async Task<Result<decimal>> CalculateFreshnessScoreAsync(Guid adId)
        {
            try
            {
                var ad = await _adRepository.GetByIdAsync(adId);
                if (ad == null)
                {
                    return Result<decimal>.Success(0);
                }

                var daysSinceCreation = (DateTime.UtcNow - ad.CreatedAt).TotalDays;
                
                // Fresher ads get higher scores, with exponential decay
                // Ads created today get score 1.0, score halves every 7 days
                var freshnessScore = Math.Max(0, Math.Pow(0.5, daysSinceCreation / 7.0));

                return Result<decimal>.Success((decimal)freshnessScore);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating freshness score for ad: {AdId}", adId);
                return Result<decimal>.Failure($"Failed to calculate freshness score: {ex.Message}");
            }
        }

        public async Task<Result<decimal>> CalculatePriceRelevanceScoreAsync(decimal? userBudget, decimal adPrice)
        {
            try
            {
                if (!userBudget.HasValue || userBudget <= 0)
                {
                    return Result<decimal>.Success(0.5m); // Neutral score if no budget information
                }

                var priceRatio = adPrice / userBudget.Value;

                // Score based on how well the price fits the budget
                decimal priceScore;
                if (priceRatio <= 0.8m)
                {
                    priceScore = 1.0m; // Well within budget
                }
                else if (priceRatio <= 1.0m)
                {
                    priceScore = 0.8m; // Close to budget
                }
                else if (priceRatio <= 1.2m)
                {
                    priceScore = 0.5m; // Slightly over budget
                }
                else if (priceRatio <= 1.5m)
                {
                    priceScore = 0.3m; // Over budget
                }
                else
                {
                    priceScore = 0.1m; // Way over budget
                }

                return Result<decimal>.Success(priceScore);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating price relevance score for price: {Price}", adPrice);
                return Result<decimal>.Failure($"Failed to calculate price relevance: {ex.Message}");
            }
        }

        public async Task<Result<decimal>> CalculateEngagementScoreAsync(Guid adId)
        {
            try
            {
                var ad = await _adRepository.GetByIdAsync(adId);
                if (ad == null)
                {
                    return Result<decimal>.Success(0);
                }

                // Calculate engagement based on views count
                // Higher view counts indicate higher engagement
                var viewsScore = Math.Min(1.0, ad.ViewsCount / 1000.0); // Normalize to max 1000 views

                // Factor in recency - newer ads with views are more engaging
                var daysSinceCreation = (DateTime.UtcNow - ad.CreatedAt).TotalDays;
                var recencyFactor = daysSinceCreation > 0 ? (decimal)(ad.ViewsCount / daysSinceCreation) : ad.ViewsCount;
                var recencyScore = Math.Min(1.0m, recencyFactor / 10m); // Normalize to max 10 views per day

                // Combine scores
                var engagementScore = ((decimal)viewsScore * 0.6m) + (recencyScore * 0.4m);

                return Result<decimal>.Success(engagementScore);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating engagement score for ad: {AdId}", adId);
                return Result<decimal>.Failure($"Failed to calculate engagement score: {ex.Message}");
            }
        }

        public async Task<Result<RecommendationDto>> ApplyBoostsAndPenaltiesAsync(RecommendationDto recommendation, string? sessionToken = null)
        {
            try
            {
                var boostedScore = recommendation.Score;
                var boostFactors = new List<string>();

                // Boost featured ads
                if (recommendation.Ad.IsFeatured && recommendation.Ad.FeaturedUntil > DateTime.UtcNow)
                {
                    boostedScore *= 1.3m;
                    boostFactors.Add("featured_boost");
                }

                // Boost urgent ads
                if (recommendation.Ad.IsUrgent && recommendation.Ad.UrgentUntil > DateTime.UtcNow)
                {
                    boostedScore *= 1.2m;
                    boostFactors.Add("urgent_boost");
                }

                // Penalize ads nearing expiration
                if (recommendation.Ad.ExpiresAt.HasValue)
                {
                    var daysToExpiry = (recommendation.Ad.ExpiresAt.Value - DateTime.UtcNow).TotalDays;
                    if (daysToExpiry < 3)
                    {
                        boostedScore *= 0.8m;
                        boostFactors.Add("expiry_penalty");
                    }
                }

                // Apply recency boost for new ads
                var daysSinceCreation = (DateTime.UtcNow - recommendation.Ad.CreatedAt).TotalDays;
                if (daysSinceCreation < 1)
                {
                    boostedScore *= 1.15m;
                    boostFactors.Add("new_ad_boost");
                }

                // Update recommendation with boosted score
                var boostedRecommendation = recommendation;
                boostedRecommendation.Score = Math.Min(boostedScore, 10m); // Cap at 10
                
                if (boostFactors.Any())
                {
                    boostedRecommendation.Metadata["boost_factors"] = boostFactors;
                }

                return Result<RecommendationDto>.Success(boostedRecommendation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error applying boosts and penalties to recommendation for ad: {AdId}", recommendation.Ad.Id);
                return Result<RecommendationDto>.Failure($"Failed to apply boosts and penalties: {ex.Message}");
            }
        }

        private async Task<Result<RecommendationDto>> EnhanceRecommendationScoreAsync(RecommendationDto recommendation, string? sessionToken)
        {
            try
            {
                var enhancedScore = recommendation.Score;
                var scoreComponents = new Dictionary<string, decimal>();

                // Base algorithm score
                scoreComponents["algorithm_score"] = recommendation.Score;

                // Add user interest score if session available
                if (!string.IsNullOrEmpty(sessionToken))
                {
                    var userInterestResult = await CalculateUserInterestScoreAsync(sessionToken, recommendation.Ad.Id);
                    if (userInterestResult.IsSuccess)
                    {
                        var userInterestScore = userInterestResult.Value;
                        enhancedScore += userInterestScore * 0.3m; // 30% weight
                        scoreComponents["user_interest"] = userInterestScore;
                    }
                }

                // Add popularity score
                var popularityResult = await CalculatePopularityScoreAsync(recommendation.Ad.Id, TimeSpan.FromDays(7));
                if (popularityResult.IsSuccess)
                {
                    var popularityScore = popularityResult.Value;
                    enhancedScore += popularityScore * 0.2m; // 20% weight
                    scoreComponents["popularity"] = popularityScore;
                }

                // Add freshness score
                var freshnessResult = await CalculateFreshnessScoreAsync(recommendation.Ad.Id);
                if (freshnessResult.IsSuccess)
                {
                    var freshnessScore = freshnessResult.Value;
                    enhancedScore += freshnessScore * 0.15m; // 15% weight
                    scoreComponents["freshness"] = freshnessScore;
                }

                // Add engagement score
                var engagementResult = await CalculateEngagementScoreAsync(recommendation.Ad.Id);
                if (engagementResult.IsSuccess)
                {
                    var engagementScore = engagementResult.Value;
                    enhancedScore += engagementScore * 0.2m; // 20% weight (reduced from 25%)
                    scoreComponents["engagement"] = engagementScore;
                }

                // Add location relevance score if session is available
                if (!string.IsNullOrEmpty(sessionToken))
                {
                    var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                    if (session != null)
                    {
                        var userLocation = session.City ?? session.Country;
                        var adLocation = recommendation.Ad.City ?? recommendation.Ad.Country;
                        
                        var locationResult = await _locationService.CalculateLocationRelevanceAsync(userLocation, adLocation);
                        if (locationResult.IsSuccess)
                        {
                            var locationScore = locationResult.Value;
                            enhancedScore += locationScore * 0.15m; // 15% weight
                            scoreComponents["location_relevance"] = locationScore;
                        }
                    }
                }

                // Apply boosts and penalties
                recommendation.Score = enhancedScore;
                var boostedResult = await ApplyBoostsAndPenaltiesAsync(recommendation, sessionToken);
                if (boostedResult.IsSuccess)
                {
                    recommendation = boostedResult.Value;
                }

                // Add score breakdown to metadata
                recommendation.Metadata["score_components"] = scoreComponents;
                recommendation.Metadata["final_score"] = recommendation.Score;

                return Result<RecommendationDto>.Success(recommendation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enhancing recommendation score for ad: {AdId}", recommendation.Ad.Id);
                return Result<RecommendationDto>.Failure($"Failed to enhance recommendation score: {ex.Message}");
            }
        }

        private static List<RecommendationDto> ApplyDiversificationAndRanking(List<RecommendationDto> recommendations)
        {
            // Sort by score initially
            var sortedRecommendations = recommendations.OrderByDescending(r => r.Score).ToList();

            // Apply diversification to avoid too many similar recommendations
            var diversifiedRecommendations = new List<RecommendationDto>();
            var usedCategories = new HashSet<Guid>();
            var maxPerCategory = Math.Max(1, recommendations.Count / 5); // Max 20% from same category

            foreach (var recommendation in sortedRecommendations)
            {
                var categoryCount = diversifiedRecommendations.Count(r => r.Ad.CategoryId == recommendation.Ad.CategoryId);
                
                if (categoryCount < maxPerCategory || usedCategories.Count < 3)
                {
                    diversifiedRecommendations.Add(recommendation);
                    usedCategories.Add(recommendation.Ad.CategoryId);
                }
                else if (diversifiedRecommendations.Count < recommendations.Count * 0.8) // Fill remaining 80%
                {
                    diversifiedRecommendations.Add(recommendation);
                }
            }

            // Final sort by enhanced score
            return diversifiedRecommendations.OrderByDescending(r => r.Score).ToList();
        }
    }
}