using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Application.Features.Recommendations.Mapping;
using Makitii.Application.Features.AnonymousTracking.Services;
using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Recommendations.Services
{
    public class LocationBasedFilteringService : ILocationBasedFilteringService
    {
        private readonly IAnonymousSessionRepository _sessionRepository;
        private readonly IAnonymousActivityRepository _activityRepository;
        private readonly IAdRepository _adRepository;
        private readonly ILogger<LocationBasedFilteringService> _logger;

        public LocationBasedFilteringService(
            IAnonymousSessionRepository sessionRepository,
            IAnonymousActivityRepository activityRepository,
            IAdRepository adRepository,
            ILogger<LocationBasedFilteringService> logger)
        {
            _sessionRepository = sessionRepository;
            _activityRepository = activityRepository;
            _adRepository = adRepository;
            _logger = logger;
        }

        public async Task<Result<List<RecommendationDto>>> GetLocationBasedRecommendationsAsync(
            string sessionToken, 
            string? userLocation = null, 
            int maxDistance = 50, 
            int limit = 10)
        {
            try
            {
                _logger.LogInformation("Getting location-based recommendations for session: {SessionToken}, location: {Location}", 
                    sessionToken, userLocation ?? "unknown");

                var currentSession = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (currentSession == null)
                {
                    return Result<List<RecommendationDto>>.Failure("Session not found");
                }

                // Determine user location - use provided location or try to get from session
                var effectiveLocation = userLocation ?? currentSession.City ?? currentSession.Country;
                
                if (string.IsNullOrEmpty(effectiveLocation))
                {
                    _logger.LogWarning("No location available for session: {SessionToken}", sessionToken);
                    return Result<List<RecommendationDto>>.Success(new List<RecommendationDto>());
                }

                // Get user's viewed ads to exclude them
                var userViewedAds = await _activityRepository.GetBySessionAndTypeAsync(currentSession.Id, AnonymousActivityType.AdView);
                var excludeAdIds = userViewedAds.Where(a => a.AdId.HasValue).Select(a => a.AdId!.Value).ToHashSet();

                var recommendations = new List<RecommendationDto>();

                // Strategy 1: Ads in the same city/location
                var sameLocationAds = await GetAdsByLocationAsync(effectiveLocation, excludeAdIds, limit);
                if (sameLocationAds.IsSuccess)
                {
                    foreach (var ad in sameLocationAds.Value)
                    {
                        recommendations.Add(new RecommendationDto
                        {
                            Ad = ad.ToAdDto(),
                            Score = 1.0m,
                            Reason = RecommendationReason.LocationProximity,
                            ReasonText = $"Located in {effectiveLocation}",
                            Metadata = new Dictionary<string, object>
                            {
                                { "user_location", effectiveLocation },
                                { "ad_location", ad.City ?? ad.Country ?? "unknown" },
                                { "location_match", "exact" },
                                { "algorithm", "location_based_exact" }
                            }
                        });
                    }
                }

                // Strategy 2: Could add coordinate-based search if user provides lat/lng in the future

                // Strategy 3: Same region/country if still need more
                if (recommendations.Count < limit)
                {
                    var regionAds = await GetAdsByRegionAsync(currentSession.Country ?? effectiveLocation, excludeAdIds, limit - recommendations.Count);
                    if (regionAds.IsSuccess)
                    {
                        foreach (var ad in regionAds.Value)
                        {
                            if (!recommendations.Any(r => r.Ad.Id == ad.Id))
                            {
                                recommendations.Add(new RecommendationDto
                                {
                                    Ad = ad.ToAdDto(),
                                    Score = 0.6m,
                                    Reason = RecommendationReason.LocationProximity,
                                    ReasonText = $"In your region ({currentSession.Country ?? effectiveLocation})",
                                    Metadata = new Dictionary<string, object>
                                    {
                                        { "user_location", effectiveLocation },
                                        { "ad_location", ad.City ?? ad.Country ?? "unknown" },
                                        { "location_match", "region" },
                                        { "algorithm", "location_based_region" }
                                    }
                                });
                            }
                        }
                    }
                }

                _logger.LogInformation("Generated {Count} location-based recommendations for session: {SessionToken}", 
                    recommendations.Count, sessionToken);

                return Result<List<RecommendationDto>>.Success(recommendations.Take(limit).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating location-based recommendations for session: {SessionToken}", sessionToken);
                return Result<List<RecommendationDto>>.Failure($"Failed to generate location-based recommendations: {ex.Message}");
            }
        }

        public async Task<Result<List<RecommendationDto>>> GetNearbyAdsAsync(
            decimal latitude, 
            decimal longitude, 
            int radiusKm = 25, 
            int limit = 10)
        {
            try
            {
                var nearbyAds = await GetAdsByCoordinatesAsync(latitude, longitude, radiusKm, new HashSet<Guid>(), limit);
                if (!nearbyAds.IsSuccess)
                {
                    return Result<List<RecommendationDto>>.Failure(nearbyAds.Error!);
                }

                var recommendations = nearbyAds.Value.Select(ad =>
                {
                    var distance = CalculateDistance(latitude, longitude, (decimal)(ad.Latitude ?? 0.0), (decimal)(ad.Longitude ?? 0.0));
                    var proximityScore = CalculateProximityScore(distance, radiusKm);

                    return new RecommendationDto
                    {
                        Ad = ad.ToAdDto(),
                        Score = proximityScore,
                        Reason = RecommendationReason.LocationProximity,
                        ReasonText = $"About {distance:F1} km away",
                        Metadata = new Dictionary<string, object>
                        {
                            { "distance_km", distance },
                            { "proximity_score", proximityScore },
                            { "search_radius_km", radiusKm },
                            { "algorithm", "nearby_search" }
                        }
                    };
                }).ToList();

                return Result<List<RecommendationDto>>.Success(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting nearby ads for coordinates: {Latitude}, {Longitude}", latitude, longitude);
                return Result<List<RecommendationDto>>.Failure($"Failed to get nearby ads: {ex.Message}");
            }
        }

        public Task<Result<decimal>> CalculateLocationRelevanceAsync(string? userLocation, string? adLocation)
        {
            try
            {
                if (string.IsNullOrEmpty(userLocation) || string.IsNullOrEmpty(adLocation))
                {
                    return Task.FromResult(Result<decimal>.Success(0.5m)); // Neutral score for missing location data
                }

                // Exact match
                if (string.Equals(userLocation, adLocation, StringComparison.OrdinalIgnoreCase))
                {
                    return Task.FromResult(Result<decimal>.Success(1.0m));
                }

                // Partial match (one contains the other)
                if (userLocation.Contains(adLocation, StringComparison.OrdinalIgnoreCase) ||
                    adLocation.Contains(userLocation, StringComparison.OrdinalIgnoreCase))
                {
                    return Task.FromResult(Result<decimal>.Success(0.8m));
                }

                // Check for common words (cities in same region)
                var userWords = userLocation.Split(new[] { ' ', ',', '-' }, StringSplitOptions.RemoveEmptyEntries);
                var adWords = adLocation.Split(new[] { ' ', ',', '-' }, StringSplitOptions.RemoveEmptyEntries);
                
                var commonWords = userWords.Intersect(adWords, StringComparer.OrdinalIgnoreCase).Count();
                if (commonWords > 0)
                {
                    var maxWords = Math.Max(userWords.Length, adWords.Length);
                    var similarity = (decimal)commonWords / maxWords;
                    return Task.FromResult(Result<decimal>.Success(0.3m + (similarity * 0.4m))); // 0.3-0.7 range
                }

                return Task.FromResult(Result<decimal>.Success(0.2m)); // Different locations
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating location relevance between {UserLocation} and {AdLocation}", userLocation, adLocation);
                return Task.FromResult(Result<decimal>.Failure($"Failed to calculate location relevance: {ex.Message}"));
            }
        }

        private async Task<Result<List<Domain.Entities.Ad>>> GetAdsByLocationAsync(string location, HashSet<Guid> excludeIds, int limit)
        {
            try
            {
                // This is a simplified implementation - in a real app you'd have more sophisticated location matching
                var ads = await _adRepository.GetAllActiveAsync();
                
                var locationAds = ads
                    .Where(a => !excludeIds.Contains(a.Id) && 
                               a.Status == AdStatus.Approved &&
                               ((!string.IsNullOrEmpty(a.City) && a.City.Contains(location, StringComparison.OrdinalIgnoreCase)) ||
                                (!string.IsNullOrEmpty(a.Country) && a.Country.Contains(location, StringComparison.OrdinalIgnoreCase)) ||
                                (!string.IsNullOrEmpty(a.Location) && a.Location.Contains(location, StringComparison.OrdinalIgnoreCase))))
                    .OrderByDescending(a => a.ViewsCount)
                    .Take(limit)
                    .ToList();

                return Result<List<Domain.Entities.Ad>>.Success(locationAds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ads by location: {Location}", location);
                return Result<List<Domain.Entities.Ad>>.Failure($"Failed to get ads by location: {ex.Message}");
            }
        }

        private async Task<Result<List<Domain.Entities.Ad>>> GetAdsByCoordinatesAsync(
            decimal latitude, 
            decimal longitude, 
            int radiusKm, 
            HashSet<Guid> excludeIds, 
            int limit)
        {
            try
            {
                var ads = await _adRepository.GetAllActiveAsync();
                
                var nearbyAds = ads
                    .Where(a => !excludeIds.Contains(a.Id) && 
                               a.Status == AdStatus.Approved &&
                               a.Latitude.HasValue && 
                               a.Longitude.HasValue)
                    .Select(a => new
                    {
                        Ad = a,
                        Distance = CalculateDistance(latitude, longitude, (decimal)a.Latitude!.Value, (decimal)a.Longitude!.Value)
                    })
                    .Where(x => x.Distance <= radiusKm)
                    .OrderBy(x => x.Distance)
                    .Take(limit)
                    .Select(x => x.Ad)
                    .ToList();

                return Result<List<Domain.Entities.Ad>>.Success(nearbyAds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ads by coordinates: {Latitude}, {Longitude}", latitude, longitude);
                return Result<List<Domain.Entities.Ad>>.Failure($"Failed to get ads by coordinates: {ex.Message}");
            }
        }

        private async Task<Result<List<Domain.Entities.Ad>>> GetAdsByRegionAsync(string region, HashSet<Guid> excludeIds, int limit)
        {
            try
            {
                var ads = await _adRepository.GetAllActiveAsync();
                
                var regionAds = ads
                    .Where(a => !excludeIds.Contains(a.Id) && 
                               a.Status == AdStatus.Approved &&
                               (!string.IsNullOrEmpty(a.Country) && a.Country.Contains(region, StringComparison.OrdinalIgnoreCase)))
                    .OrderByDescending(a => a.ViewsCount)
                    .Take(limit)
                    .ToList();

                return Result<List<Domain.Entities.Ad>>.Success(regionAds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ads by region: {Region}", region);
                return Result<List<Domain.Entities.Ad>>.Failure($"Failed to get ads by region: {ex.Message}");
            }
        }

        private static decimal CalculateDistance(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            // Haversine formula for calculating distance between two points on Earth
            const decimal R = 6371; // Earth's radius in kilometers

            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);

            var a = Math.Sin((double)dLat / 2) * Math.Sin((double)dLat / 2) +
                    Math.Cos((double)ToRadians(lat1)) * Math.Cos((double)ToRadians(lat2)) *
                    Math.Sin((double)dLon / 2) * Math.Sin((double)dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * (decimal)c;
        }

        private static decimal ToRadians(decimal degrees)
        {
            return degrees * (decimal)Math.PI / 180m;
        }

        private static decimal CalculateProximityScore(decimal distance, int maxDistance)
        {
            if (distance <= 0) return 1.0m;
            if (distance >= maxDistance) return 0.1m;

            // Exponential decay - closer ads get higher scores
            var normalizedDistance = distance / maxDistance;
            return Math.Max(0.1m, (decimal)Math.Exp(-2.0 * (double)normalizedDistance));
        }
    }
}