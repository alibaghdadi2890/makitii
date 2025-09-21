using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Application.Features.Recommendations.Mapping;
using Makitii.Application.Features.AnonymousTracking.Services;
using Makitii.Domain.Common;
using Makitii.Domain.Enums;
using System.Text.RegularExpressions;

namespace Makitii.Application.Features.Recommendations.Services
{
    public class ContentBasedFilteringService : IContentBasedFilteringService
    {
        private readonly IAnonymousSessionRepository _sessionRepository;
        private readonly IAnonymousActivityRepository _activityRepository;
        private readonly IAnonymousInterestRepository _interestRepository;
        private readonly IAdRepository _adRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<ContentBasedFilteringService> _logger;

        public ContentBasedFilteringService(
            IAnonymousSessionRepository sessionRepository,
            IAnonymousActivityRepository activityRepository,
            IAnonymousInterestRepository interestRepository,
            IAdRepository adRepository,
            ICategoryRepository categoryRepository,
            ILogger<ContentBasedFilteringService> logger)
        {
            _sessionRepository = sessionRepository;
            _activityRepository = activityRepository;
            _interestRepository = interestRepository;
            _adRepository = adRepository;
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        public async Task<Result<List<RecommendationDto>>> GetContentBasedRecommendationsAsync(string sessionToken, int limit = 10)
        {
            try
            {
                _logger.LogInformation("Getting content-based recommendations for session: {SessionToken}", sessionToken);

                var currentSession = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (currentSession == null)
                {
                    return Result<List<RecommendationDto>>.Failure("Session not found");
                }

                // Get user's viewed ads and interests
                var userViewedAds = await _activityRepository.GetBySessionAndTypeAsync(currentSession.Id, AnonymousActivityType.AdView);
                var userInterests = await _interestRepository.GetBySessionIdAsync(currentSession.Id);

                var recommendations = new List<RecommendationDto>();
                var processedAds = new HashSet<Guid>();

                // Get viewed ad IDs to exclude
                var excludeAdIds = userViewedAds.Where(a => a.AdId.HasValue).Select(a => a.AdId!.Value).ToHashSet();

                // Strategy 1: Recommend based on similar ads to viewed ones
                foreach (var viewedAd in userViewedAds.Where(a => a.AdId.HasValue).Take(5))
                {
                    var sourceAdId = viewedAd.AdId!.Value;
                    var similarAdsResult = await GetSimilarAdsAsync(sourceAdId, 5);
                    
                    if (similarAdsResult.IsSuccess)
                    {
                        foreach (var similarAd in similarAdsResult.Value)
                        {
                            if (!excludeAdIds.Contains(similarAd.Ad.Id) && !processedAds.Contains(similarAd.Ad.Id))
                            {
                                processedAds.Add(similarAd.Ad.Id);
                                recommendations.Add(similarAd);
                                
                                if (recommendations.Count >= limit) break;
                            }
                        }
                    }
                    
                    if (recommendations.Count >= limit) break;
                }

                // Strategy 2: Recommend based on category interests
                if (recommendations.Count < limit)
                {
                    var categoryRecommendations = await GetCategoryBasedRecommendationsAsync(sessionToken, null, limit - recommendations.Count);
                    if (categoryRecommendations.IsSuccess)
                    {
                        foreach (var categoryRec in categoryRecommendations.Value)
                        {
                            if (!excludeAdIds.Contains(categoryRec.Ad.Id) && !processedAds.Contains(categoryRec.Ad.Id))
                            {
                                processedAds.Add(categoryRec.Ad.Id);
                                recommendations.Add(categoryRec);
                            }
                        }
                    }
                }

                _logger.LogInformation("Generated {Count} content-based recommendations for session: {SessionToken}", 
                    recommendations.Count, sessionToken);

                return Result<List<RecommendationDto>>.Success(recommendations.Take(limit).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating content-based recommendations for session: {SessionToken}", sessionToken);
                return Result<List<RecommendationDto>>.Failure($"Failed to generate content-based recommendations: {ex.Message}");
            }
        }

        public async Task<Result<List<RecommendationDto>>> GetSimilarAdsAsync(Guid adId, int limit = 10)
        {
            try
            {
                var sourceAd = await _adRepository.GetByIdWithDetailsAsync(adId);
                if (sourceAd == null)
                {
                    return Result<List<RecommendationDto>>.Failure("Source ad not found");
                }

                // Get candidate ads from the same category
                var candidateAds = await _adRepository.GetByCategoryIdAsync(sourceAd.CategoryId);
                var activeAds = candidateAds
                    .Where(a => a.Id != adId && a.Status == AdStatus.Approved)
                    .ToList();

                if (!activeAds.Any())
                {
                    return Result<List<RecommendationDto>>.Success(new List<RecommendationDto>());
                }

                // Calculate similarity scores
                var candidateAdIds = activeAds.Select(a => a.Id).ToList();
                var similarityScoresResult = await CalculateAdSimilarityScoresAsync(adId, candidateAdIds);
                
                if (!similarityScoresResult.IsSuccess)
                {
                    return Result<List<RecommendationDto>>.Failure(similarityScoresResult.Error!);
                }

                var recommendations = new List<RecommendationDto>();
                
                foreach (var scoreKvp in similarityScoresResult.Value.OrderByDescending(kvp => kvp.Value).Take(limit))
                {
                    var candidateAd = activeAds.FirstOrDefault(a => a.Id == scoreKvp.Key);
                    if (candidateAd != null)
                    {
                        recommendations.Add(new RecommendationDto
                        {
                            Ad = candidateAd.ToAdDto(),
                            Score = scoreKvp.Value,
                            Reason = RecommendationReason.SimilarAds,
                            ReasonText = $"Similar to '{sourceAd.Title}'",
                            Metadata = new Dictionary<string, object>
                            {
                                { "source_ad_id", adId },
                                { "similarity_score", scoreKvp.Value },
                                { "algorithm", "content_based_similarity" },
                                { "category_match", true }
                            }
                        });
                    }
                }

                return Result<List<RecommendationDto>>.Success(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting similar ads for ad: {AdId}", adId);
                return Result<List<RecommendationDto>>.Failure($"Failed to get similar ads: {ex.Message}");
            }
        }

        public async Task<Result<Dictionary<Guid, decimal>>> CalculateAdSimilarityScoresAsync(Guid sourceAdId, List<Guid> candidateAdIds)
        {
            try
            {
                var similarities = new Dictionary<Guid, decimal>();
                var sourceAd = await _adRepository.GetByIdWithDetailsAsync(sourceAdId);
                
                if (sourceAd == null)
                {
                    return Result<Dictionary<Guid, decimal>>.Failure("Source ad not found");
                }

                foreach (var candidateAdId in candidateAdIds)
                {
                    var candidateAd = await _adRepository.GetByIdWithDetailsAsync(candidateAdId);
                    if (candidateAd == null) continue;

                    var similarityResult = await CalculateContentSimilarityAsync(sourceAdId, candidateAdId);
                    if (similarityResult.IsSuccess && similarityResult.Value > 0)
                    {
                        similarities[candidateAdId] = similarityResult.Value;
                    }
                }

                return Result<Dictionary<Guid, decimal>>.Success(similarities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating ad similarity scores for source ad: {SourceAdId}", sourceAdId);
                return Result<Dictionary<Guid, decimal>>.Failure($"Failed to calculate similarity scores: {ex.Message}");
            }
        }

        public async Task<Result<List<RecommendationDto>>> GetCategoryBasedRecommendationsAsync(string sessionToken, Guid? categoryId = null, int limit = 10)
        {
            try
            {
                var currentSession = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (currentSession == null)
                {
                    return Result<List<RecommendationDto>>.Failure("Session not found");
                }

                var userInterests = await _interestRepository.GetBySessionIdAsync(currentSession.Id);
                var recommendations = new List<RecommendationDto>();

                // Get user's viewed ads to exclude them
                var userViewedAds = await _activityRepository.GetBySessionAndTypeAsync(currentSession.Id, AnonymousActivityType.AdView);
                var excludeAdIds = userViewedAds.Where(a => a.AdId.HasValue).Select(a => a.AdId!.Value).ToHashSet();

                // If specific category is requested, focus on that
                if (categoryId.HasValue)
                {
                    var categoryAds = await _adRepository.GetByCategoryIdAsync(categoryId.Value);
                    var activeAds = categoryAds
                        .Where(a => a.Status == AdStatus.Approved && !excludeAdIds.Contains(a.Id))
                        .OrderByDescending(a => a.ViewsCount)
                        .Take(limit)
                        .ToList();

                    foreach (var ad in activeAds)
                    {
                        recommendations.Add(new RecommendationDto
                        {
                            Ad = ad.ToAdDto(),
                            Score = 1.0m,
                            Reason = RecommendationReason.CategoryInterest,
                            ReasonText = "Based on your category interest",
                            Metadata = new Dictionary<string, object>
                            {
                                { "category_id", categoryId.Value },
                                { "algorithm", "category_based" }
                            }
                        });
                    }
                }
                else
                {
                    // Recommend from top interest categories
                    var topInterests = userInterests
                        .OrderByDescending(i => i.InterestScore)
                        .Take(5)
                        .ToList();

                    foreach (var interest in topInterests)
                    {
                        if (recommendations.Count >= limit) break;

                        var categoryAds = await _adRepository.GetByCategoryIdAsync(interest.CategoryId);
                        var activeAds = categoryAds
                            .Where(a => a.Status == AdStatus.Approved && !excludeAdIds.Contains(a.Id))
                            .OrderByDescending(a => a.ViewsCount)
                            .Take(Math.Max(1, limit / topInterests.Count))
                            .ToList();

                        foreach (var ad in activeAds)
                        {
                            if (recommendations.Count >= limit) break;

                            recommendations.Add(new RecommendationDto
                            {
                                Ad = ad.ToAdDto(),
                                Score = interest.InterestScore / 10m, // Normalize score
                                Reason = RecommendationReason.CategoryInterest,
                                ReasonText = $"Based on your interest in {interest.Category?.Name ?? "this category"}",
                                Metadata = new Dictionary<string, object>
                                {
                                    { "category_id", interest.CategoryId },
                                    { "interest_score", interest.InterestScore },
                                    { "algorithm", "category_interest_based" }
                                }
                            });
                        }
                    }
                }

                return Result<List<RecommendationDto>>.Success(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating category-based recommendations for session: {SessionToken}", sessionToken);
                return Result<List<RecommendationDto>>.Failure($"Failed to generate category-based recommendations: {ex.Message}");
            }
        }

        public async Task<Result<decimal>> CalculateContentSimilarityAsync(Guid adId1, Guid adId2)
        {
            try
            {
                var ad1 = await _adRepository.GetByIdWithDetailsAsync(adId1);
                var ad2 = await _adRepository.GetByIdWithDetailsAsync(adId2);

                if (ad1 == null || ad2 == null)
                {
                    return Result<decimal>.Success(0);
                }

                var totalSimilarity = 0m;
                var factorCount = 0;

                // 1. Category similarity (highest weight)
                if (ad1.CategoryId == ad2.CategoryId)
                {
                    totalSimilarity += 0.4m;
                }
                factorCount++;

                // 2. Price similarity
                if (ad1.Price.HasValue && ad2.Price.HasValue)
                {
                    var priceDiff = Math.Abs(ad1.Price.Value - ad2.Price.Value);
                    var avgPrice = (ad1.Price.Value + ad2.Price.Value) / 2;
                    var priceDeviation = avgPrice > 0 ? priceDiff / avgPrice : 0;
                    var priceSimilarity = Math.Max(0, 1 - priceDeviation);
                    totalSimilarity += (decimal)priceSimilarity * 0.2m;
                }
                factorCount++;

                // 3. Location similarity
                if (!string.IsNullOrEmpty(ad1.City) && !string.IsNullOrEmpty(ad2.City))
                {
                    var locationSimilarity = string.Equals(ad1.City, ad2.City, StringComparison.OrdinalIgnoreCase) ? 1m : 0m;
                    totalSimilarity += locationSimilarity * 0.15m;
                }
                factorCount++;

                // 4. Text similarity (title and description)
                var titleSimilarity = CalculateTextSimilarity(ad1.Title, ad2.Title);
                var descriptionSimilarity = CalculateTextSimilarity(ad1.Description, ad2.Description);
                var textSimilarity = (titleSimilarity * 0.7m) + (descriptionSimilarity * 0.3m);
                totalSimilarity += textSimilarity * 0.2m;
                factorCount++;

                // 5. Tags similarity
                if (!string.IsNullOrEmpty(ad1.Tags) && !string.IsNullOrEmpty(ad2.Tags))
                {
                    var tags1 = ad1.GetTagsList();
                    var tags2 = ad2.GetTagsList();
                    var tagsSimilarity = CalculateJaccardSimilarity(tags1, tags2);
                    totalSimilarity += tagsSimilarity * 0.05m;
                }
                factorCount++;

                // Normalize by actual factors considered
                var finalSimilarity = factorCount > 0 ? totalSimilarity : 0m;

                return Result<decimal>.Success(Math.Min(1m, Math.Max(0m, finalSimilarity)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating content similarity between ads: {AdId1} and {AdId2}", adId1, adId2);
                return Result<decimal>.Failure($"Failed to calculate content similarity: {ex.Message}");
            }
        }

        private static decimal CalculateTextSimilarity(string text1, string text2)
        {
            if (string.IsNullOrEmpty(text1) || string.IsNullOrEmpty(text2))
                return 0;

            // Simple word-based similarity using Jaccard index
            var words1 = ExtractWords(text1.ToLowerInvariant());
            var words2 = ExtractWords(text2.ToLowerInvariant());

            return CalculateJaccardSimilarity(words1, words2);
        }

        private static List<string> ExtractWords(string text)
        {
            if (string.IsNullOrEmpty(text)) return new List<string>();

            // Extract words, removing common stop words
            var words = Regex.Matches(text, @"\b\w{3,}\b") // Words with 3+ characters
                           .Cast<Match>()
                           .Select(m => m.Value)
                           .Where(w => !IsStopWord(w))
                           .Distinct()
                           .ToList();

            return words;
        }

        private static bool IsStopWord(string word)
        {
            var stopWords = new HashSet<string>
            {
                "the", "and", "for", "are", "but", "not", "you", "all", "can", "had", "her", "was", "one", "our", "out", "day",
                "get", "has", "him", "his", "how", "man", "new", "now", "old", "see", "two", "way", "who", "boy", "did",
                "its", "let", "put", "say", "she", "too", "use", "with", "have", "from", "they", "know", "want", "been",
                "good", "much", "some", "time", "very", "when", "come", "here", "just", "like", "long", "make", "many",
                "over", "such", "take", "than", "them", "well", "were"
            };

            return stopWords.Contains(word);
        }

        private static decimal CalculateJaccardSimilarity<T>(IEnumerable<T> set1, IEnumerable<T> set2)
        {
            var hashSet1 = new HashSet<T>(set1);
            var hashSet2 = new HashSet<T>(set2);

            var intersection = hashSet1.Intersect(hashSet2).Count();
            var union = hashSet1.Union(hashSet2).Count();

            return union > 0 ? (decimal)intersection / union : 0;
        }
    }
}