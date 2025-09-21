using Makitii.Application.Common.Events;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Application.Features.AnonymousTracking.Services;
using Makitii.Domain.Enums;
using Makitii.Domain.Events;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Ads.EventHandlers
{
    public class AdViewedEventHandler : IDomainEventHandler<AdViewedEvent>
    {
        private readonly IAdRepository _adRepository;
        private readonly IAnonymousSessionService _anonymousSessionService;
        private readonly IAnonymousActivityService _anonymousActivityService;
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<AdViewedEventHandler> _logger;

        // Deduplication cache duration (5 minutes)
        private static readonly TimeSpan DeduplicationWindow = TimeSpan.FromMinutes(5);

        public AdViewedEventHandler(
            IAdRepository adRepository,
            IAnonymousSessionService anonymousSessionService,
            IAnonymousActivityService anonymousActivityService,
            IMemoryCache memoryCache,
            ILogger<AdViewedEventHandler> logger)
        {
            _adRepository = adRepository;
            _anonymousSessionService = anonymousSessionService;
            _anonymousActivityService = anonymousActivityService;
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public async Task Handle(AdViewedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check for duplicate views within the deduplication window
                if (await IsDuplicateViewAsync(domainEvent))
                {
                    _logger.LogDebug("Duplicate view detected for Ad {AdId}, skipping", domainEvent.AdId);
                    return;
                }

                // Increment view count
                await IncrementViewCountAsync(domainEvent.AdId, cancellationToken);

                // Track anonymous activity if session token is provided
                if (!string.IsNullOrEmpty(domainEvent.SessionToken))
                {
                    await TrackAnonymousActivityAsync(domainEvent, cancellationToken);
                }

                // Cache this view for deduplication
                await CacheViewForDeduplicationAsync(domainEvent);

                _logger.LogInformation("Successfully processed view for Ad {AdId} from {Source}", 
                    domainEvent.AdId, 
                    domainEvent.IsAuthenticated ? "authenticated user" : "anonymous session");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing AdViewedEvent for Ad {AdId}", domainEvent.AdId);
                // Don't rethrow - we don't want to break the application for view tracking issues
            }
        }

        private Task<bool> IsDuplicateViewAsync(AdViewedEvent domainEvent)
        {
            var cacheKey = GenerateDeduplicationKey(domainEvent);
            return Task.FromResult(_memoryCache.TryGetValue(cacheKey, out _));
        }

        private Task CacheViewForDeduplicationAsync(AdViewedEvent domainEvent)
        {
            var cacheKey = GenerateDeduplicationKey(domainEvent);
            _memoryCache.Set(cacheKey, true, DeduplicationWindow);
            return Task.CompletedTask;
        }

        private string GenerateDeduplicationKey(AdViewedEvent domainEvent)
        {
            // Create a unique key based on ad, user/session, and IP to prevent duplicate counting
            string identifier;
            
            if (domainEvent.IsAuthenticated)
            {
                identifier = $"user:{domainEvent.UserId}";
            }
            else if (!string.IsNullOrEmpty(domainEvent.SessionToken))
            {
                identifier = $"session:{domainEvent.SessionToken}";
            }
            else if (!string.IsNullOrEmpty(domainEvent.IpAddress))
            {
                identifier = $"ip:{domainEvent.IpAddress}";
            }
            else
            {
                // Fallback for cases where we have minimal identification
                // Use a general anonymous key - this means less precise deduplication
                // but prevents completely missing cache entries
                identifier = "anonymous";
            }
            
            return $"ad_view:{domainEvent.AdId}:{identifier}";
        }

        private async Task IncrementViewCountAsync(Guid adId, CancellationToken cancellationToken)
        {
            try
            {
                var ad = await _adRepository.GetByIdAsync(adId, cancellationToken);
                if (ad != null && ad.IsActive)
                {
                    ad.ViewsCount++;
                    await _adRepository.UpdateAdViewsCountAsync(adId, ad.ViewsCount, cancellationToken);
                    //await _adRepository.UpdateAsync(ad, cancellationToken);
                    
                    _logger.LogDebug("Incremented view count for Ad {AdId} to {ViewCount}", 
                        adId, ad.ViewsCount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to increment view count for Ad {AdId}", adId);
                throw;
            }
        }

        private async Task TrackAnonymousActivityAsync(AdViewedEvent domainEvent, CancellationToken cancellationToken)
        {
            try
            {
                // Create or update anonymous session
                var sessionRequest = new CreateAnonymousSessionRequest
                {
                    IpAddress = domainEvent.IpAddress,
                    UserAgent = domainEvent.UserAgent,
                    Country = domainEvent.Country,
                    City = domainEvent.City,
                    Region = domainEvent.Region
                };

                var sessionResult = await _anonymousSessionService.GetOrCreateSessionAsync(
                    domainEvent.SessionToken!, sessionRequest);
                
                if (sessionResult.IsSuccess)
                {
                    // Track the ad view activity
                    var activityRequest = new TrackActivityRequest
                    {
                        SessionToken = domainEvent.SessionToken!,
                        ActivityType = AnonymousActivityType.AdView,
                        AdId = domainEvent.AdId,
                        CategoryId = domainEvent.CategoryId,
                        DwellTimeSeconds = domainEvent.DwellTimeSeconds,
                        ReferrerUrl = domainEvent.ReferrerUrl,
                        PageUrl = domainEvent.PageUrl
                    };

                    var activityResult = await _anonymousActivityService.TrackActivityAsync(activityRequest);
                    if (activityResult.IsSuccess)
                    {
                        // Update last activity timestamp
                        await _anonymousSessionService.UpdateLastActivityAsync(domainEvent.SessionToken!);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to track anonymous activity for Ad {AdId}, session {SessionToken}: {Error}", 
                            domainEvent.AdId, domainEvent.SessionToken, activityResult.Error);
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to create/get anonymous session for token {SessionToken}: {Error}", 
                        domainEvent.SessionToken, sessionResult.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error tracking anonymous activity for Ad {AdId}", domainEvent.AdId);
                // Don't rethrow - anonymous tracking failures shouldn't break view processing
            }
        }
    }
}