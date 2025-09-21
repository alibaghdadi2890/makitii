using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Makitii.Application.Features.Recommendations.Services
{
    public class RecommendationCacheService : IRecommendationCacheService
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<RecommendationCacheService> _logger;
        
        // Cache configuration
        private readonly TimeSpan _defaultExpiry = TimeSpan.FromMinutes(15);
        private readonly TimeSpan _similarAdsExpiry = TimeSpan.FromHours(1);
        private readonly TimeSpan _locationBasedExpiry = TimeSpan.FromMinutes(30);
        private readonly int _maxCacheSize = 10000;

        public RecommendationCacheService(
            IMemoryCache cache,
            ILogger<RecommendationCacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<Result<RecommendationResponse?>> GetCachedRecommendationsAsync(RecommendationRequest request)
        {
            try
            {
                var cacheKey = GenerateRecommendationCacheKey(request);
                
                if (_cache.TryGetValue(cacheKey, out RecommendationResponse? cachedResponse))
                {
                    _logger.LogDebug("Cache hit for recommendations: {CacheKey}", cacheKey);
                    return Result<RecommendationResponse?>.Success(cachedResponse);
                }

                _logger.LogDebug("Cache miss for recommendations: {CacheKey}", cacheKey);
                return Result<RecommendationResponse?>.Success(null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cached recommendations");
                return Result<RecommendationResponse?>.Failure($"Cache retrieval failed: {ex.Message}");
            }
        }

        public async Task<Result> SetCachedRecommendationsAsync(RecommendationRequest request, RecommendationResponse response)
        {
            try
            {
                var cacheKey = GenerateRecommendationCacheKey(request);
                var expiry = GetExpiryForRequest(request);

                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiry,
                    Priority = CacheItemPriority.Normal,
                    Size = EstimateResponseSize(response)
                };

                // Add eviction callback for monitoring
                cacheOptions.PostEvictionCallbacks.Add(new PostEvictionCallbackRegistration
                {
                    EvictionCallback = (key, value, reason, state) =>
                    {
                        _logger.LogDebug("Cache entry evicted: {Key}, Reason: {Reason}", key, reason);
                    }
                });

                _cache.Set(cacheKey, response, cacheOptions);
                
                _logger.LogDebug("Cached recommendations: {CacheKey}, Expiry: {Expiry}", cacheKey, expiry);
                
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting cached recommendations");
                return Result.Failure($"Cache storage failed: {ex.Message}");
            }
        }

        public async Task<Result<List<RecommendationDto>?>> GetCachedSimilarAdsAsync(Guid adId, int limit)
        {
            try
            {
                var cacheKey = GenerateSimilarAdsCacheKey(adId, limit);
                
                if (_cache.TryGetValue(cacheKey, out List<RecommendationDto>? cachedAds))
                {
                    _logger.LogDebug("Cache hit for similar ads: {AdId}", adId);
                    return Result<List<RecommendationDto>?>.Success(cachedAds);
                }

                _logger.LogDebug("Cache miss for similar ads: {AdId}", adId);
                return Result<List<RecommendationDto>?>.Success(null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cached similar ads for ad: {AdId}", adId);
                return Result<List<RecommendationDto>?>.Failure($"Cache retrieval failed: {ex.Message}");
            }
        }

        public async Task<Result> SetCachedSimilarAdsAsync(Guid adId, int limit, List<RecommendationDto> recommendations)
        {
            try
            {
                var cacheKey = GenerateSimilarAdsCacheKey(adId, limit);

                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = _similarAdsExpiry,
                    Priority = CacheItemPriority.High, // Similar ads are more stable
                    Size = EstimateRecommendationsSize(recommendations)
                };

                _cache.Set(cacheKey, recommendations, cacheOptions);
                
                _logger.LogDebug("Cached similar ads: {AdId}, Count: {Count}", adId, recommendations.Count);
                
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting cached similar ads for ad: {AdId}", adId);
                return Result.Failure($"Cache storage failed: {ex.Message}");
            }
        }

        public async Task<Result> InvalidateCacheForSessionAsync(string sessionToken)
        {
            try
            {
                // Since IMemoryCache doesn't support pattern-based invalidation,
                // we'll use a simple approach with cache tags in the future
                // For now, we'll log the invalidation request
                
                _logger.LogInformation("Cache invalidation requested for session: {SessionToken}", sessionToken);
                
                // In a production environment, you might want to use a more sophisticated
                // caching solution like Redis with tag-based invalidation
                
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error invalidating cache for session: {SessionToken}", sessionToken);
                return Result.Failure($"Cache invalidation failed: {ex.Message}");
            }
        }

        public async Task<Result> InvalidateCacheForAdAsync(Guid adId)
        {
            try
            {
                // Invalidate similar ads cache when an ad is updated/deleted
                _logger.LogInformation("Cache invalidation requested for ad: {AdId}", adId);
                
                // In a real implementation, you'd remove all cache entries related to this ad
                
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error invalidating cache for ad: {AdId}", adId);
                return Result.Failure($"Cache invalidation failed: {ex.Message}");
            }
        }

        public Task<Result<Dictionary<string, object>>> GetCacheStatsAsync()
        {
            try
            {
                // IMemoryCache doesn't expose detailed statistics
                // In a production environment, you'd track these manually or use Redis
                var stats = new Dictionary<string, object>
                {
                    { "cache_type", "memory" },
                    { "timestamp", DateTime.UtcNow },
                    { "note", "Detailed stats not available with IMemoryCache" }
                };

                return Task.FromResult(Result<Dictionary<string, object>>.Success(stats));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cache stats");
                return Task.FromResult(Result<Dictionary<string, object>>.Failure($"Failed to get cache stats: {ex.Message}"));
            }
        }

        private string GenerateRecommendationCacheKey(RecommendationRequest request)
        {
            // Create a deterministic cache key based on request parameters
            var keyData = new
            {
                SessionToken = request.SessionToken ?? "anonymous",
                Type = request.Type,
                Limit = request.Limit,
                CategoryId = request.CategoryId,
                Location = request.Location,
                MinPrice = request.MinPrice,
                MaxPrice = request.MaxPrice,
                ExcludeAdIds = request.ExcludeAdIds?.OrderBy(x => x).ToArray()
            };

            var json = JsonSerializer.Serialize(keyData);
            var hash = ComputeSHA256Hash(json);
            
            return $"rec:{hash}";
        }

        private static string GenerateSimilarAdsCacheKey(Guid adId, int limit)
        {
            return $"similar:{adId}:{limit}";
        }

        private TimeSpan GetExpiryForRequest(RecommendationRequest request)
        {
            return request.Type switch
            {
                RecommendationType.LocationBased => _locationBasedExpiry,
                RecommendationType.Popular => TimeSpan.FromMinutes(5), // Popular ads change frequently
                RecommendationType.Trending => TimeSpan.FromMinutes(10), // Trending changes often
                _ => _defaultExpiry
            };
        }

        private static int EstimateResponseSize(RecommendationResponse response)
        {
            // Rough estimation of memory usage
            var baseSize = 1000; // Base object overhead
            var perRecommendation = 500; // Estimated size per recommendation
            
            return baseSize + (response.Recommendations.Count * perRecommendation);
        }

        private static int EstimateRecommendationsSize(List<RecommendationDto> recommendations)
        {
            return recommendations.Count * 500; // Estimated size per recommendation
        }

        private static string ComputeSHA256Hash(string input)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes)[..16]; // Take first 16 characters for shorter keys
        }
    }
}