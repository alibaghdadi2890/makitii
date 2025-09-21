using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Domain.Entities;

namespace Makitii.Application.Features.AnonymousTracking.Mapping
{
    public static class AnonymousTrackingMappingExtensions
    {
        public static AnonymousSessionDto ToAnonymousSessionDto(this AnonymousSession session)
        {
            return new AnonymousSessionDto
            {
                Id = session.Id,
                SessionToken = session.SessionToken,
                Country = session.Country,
                City = session.City,
                Region = session.Region,
                CreatedAt = session.CreatedAt,
                LastActivityAt = session.LastActivityAt,
                ExpiresAt = session.ExpiresAt,
                IsExpired = session.IsExpired,
                ActivityCount = session.Activities?.Count ?? 0,
                Interests = session.Interests?.Select(i => i.ToAnonymousInterestDto()).ToList() ?? new List<AnonymousInterestDto>()
            };
        }

        public static AnonymousActivityDto ToAnonymousActivityDto(this AnonymousActivity activity)
        {
            return new AnonymousActivityDto
            {
                Id = activity.Id,
                AnonymousSessionId = activity.AnonymousSessionId,
                ActivityType = activity.ActivityType,
                AdId = activity.AdId,
                CategoryId = activity.CategoryId,
                SearchQuery = activity.SearchQuery,
                SearchFilters = activity.SearchFilters,
                DwellTimeSeconds = activity.DwellTimeSeconds,
                ReferrerUrl = activity.ReferrerUrl,
                PageUrl = activity.PageUrl,
                CreatedAt = activity.CreatedAt
            };
        }

        public static AnonymousInterestDto ToAnonymousInterestDto(this AnonymousInterest interest)
        {
            return new AnonymousInterestDto
            {
                Id = interest.Id,
                AnonymousSessionId = interest.AnonymousSessionId,
                CategoryId = interest.CategoryId,
                CategoryName = interest.Category?.Name ?? "Unknown",
                InteractionCount = interest.InteractionCount,
                InterestScore = interest.InterestScore,
                LastInteractionAt = interest.LastInteractionAt,
                CreatedAt = interest.CreatedAt
            };
        }

        public static AnonymousActivity ToAnonymousActivity(this TrackActivityRequest request, Guid sessionId)
        {
            return new AnonymousActivity
            {
                Id = Guid.NewGuid(),
                AnonymousSessionId = sessionId,
                ActivityType = request.ActivityType,
                AdId = request.AdId,
                CategoryId = request.CategoryId,
                SearchQuery = request.SearchQuery,
                SearchFilters = request.SearchFilters,
                DwellTimeSeconds = request.DwellTimeSeconds,
                ReferrerUrl = request.ReferrerUrl,
                PageUrl = request.PageUrl,
                AdditionalData = request.AdditionalData,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "anonymous_system"
            };
        }
    }
}