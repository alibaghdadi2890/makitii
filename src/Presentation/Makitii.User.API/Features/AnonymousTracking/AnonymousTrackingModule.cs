using Carter;
using FluentValidation;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Application.Features.AnonymousTracking.Services;

namespace Makitii.User.API.Features.AnonymousTracking
{
    public class AnonymousTrackingModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/anonymous-tracking")
                .WithTags("Anonymous Tracking")
                .AllowAnonymous();

            // Session management
            group.MapPost("/session", CreateSession)
                .WithName("CreateAnonymousSession")
                .WithSummary("Create anonymous session")
                .WithDescription("Creates a new anonymous session for tracking user behavior");

            group.MapGet("/session/{sessionToken}", GetSession)
                .WithName("GetAnonymousSession")
                .WithSummary("Get anonymous session")
                .WithDescription("Retrieves anonymous session details and activity summary");

            // Activity tracking
            group.MapPost("/search", TrackSearch)
                .WithName("TrackSearch")
                .WithSummary("Track search query")
                .WithDescription("Tracks a search query with filters for anonymous user behavior analysis");

            group.MapPost("/category-browse", TrackCategoryBrowse)
                .WithName("TrackCategoryBrowse")
                .WithSummary("Track category browsing")
                .WithDescription("Tracks when an anonymous user browses a specific category");

            group.MapPost("/filter-apply", TrackFilterApplication)
                .WithName("TrackFilterApplication")
                .WithSummary("Track filter application")
                .WithDescription("Tracks when an anonymous user applies search filters");

            // Analytics and insights
            group.MapGet("/analytics/{sessionToken}", GetSearchAnalytics)
                .WithName("GetSearchAnalytics")
                .WithSummary("Get search analytics")
                .WithDescription("Returns search analytics and behavior patterns for an anonymous session");

            group.MapGet("/interests/{sessionToken}", GetUserInterests)
                .WithName("GetUserInterests")
                .WithSummary("Get user interests")
                .WithDescription("Returns calculated interest profile for an anonymous user");

            group.MapGet("/activity/{sessionToken}", GetActivitySummary)
                .WithName("GetActivitySummary")
                .WithSummary("Get activity summary")
                .WithDescription("Returns comprehensive activity summary for an anonymous session");

            group.MapGet("/popular-searches", GetPopularSearches)
                .WithName("GetPopularSearches")
                .WithSummary("Get popular search queries")
                .WithDescription("Returns trending search queries across all anonymous users");
        }

        private static async Task<IResult> CreateSession(
            CreateAnonymousSessionRequest request,
            IAnonymousSessionService sessionService,
            HttpContext context)
        {
            // Enrich with context data
            request.IpAddress ??= context.Connection.RemoteIpAddress?.ToString();
            request.UserAgent ??= context.Request.Headers.UserAgent.ToString();

            var result = await sessionService.CreateSessionAsync(request);
            return result.Match<IResult>(
                onSuccess: session => Results.Created($"/api/anonymous-tracking/session/{session.SessionToken}", session),
                onFailure: error => result.ToHttpResult()
            );
        }

        private static async Task<IResult> GetSession(
            string sessionToken,
            IAnonymousSessionService sessionService)
        {
            var result = await sessionService.GetSessionAsync(sessionToken);
            return result.ToHttpResult();
        }

        private static async Task<IResult> TrackSearch(
            TrackSearchRequest request,
            IAnonymousActivityService activityService,
            HttpContext context,
            IValidator<TrackSearchRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(validationResult.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage).ToArray()
                    ));
            }

            // Enrich with context data
            request.IpAddress ??= context.Connection.RemoteIpAddress?.ToString();
            request.UserAgent ??= context.Request.Headers.UserAgent.ToString();
            request.PageUrl ??= context.Request.Headers.Referer.ToString();

            var result = await activityService.TrackSearchAsync(request);
            return result.Match<IResult>(
                onSuccess: activity => Results.Created($"/api/anonymous-tracking/activity/{activity.Id}", activity),
                onFailure: error => result.ToHttpResult()
            );
        }

        private static async Task<IResult> TrackCategoryBrowse(
            BrowseCategoryRequest request,
            IAnonymousActivityService activityService,
            HttpContext context,
            IValidator<BrowseCategoryRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(validationResult.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage).ToArray()
                    ));
            }

            // Enrich with context data
            request.IpAddress ??= context.Connection.RemoteIpAddress?.ToString();
            request.UserAgent ??= context.Request.Headers.UserAgent.ToString();
            request.PageUrl ??= context.Request.Headers.Referer.ToString();

            var result = await activityService.TrackCategoryBrowseAsync(request);
            return result.Match<IResult>(
                onSuccess: activity => Results.Created($"/api/anonymous-tracking/activity/{activity.Id}", activity),
                onFailure: error => result.ToHttpResult()
            );
        }

        private static async Task<IResult> TrackFilterApplication(
            ApplyFilterRequest request,
            IAnonymousActivityService activityService,
            IValidator<ApplyFilterRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(validationResult.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage).ToArray()
                    ));
            }

            var result = await activityService.TrackFilterApplicationAsync(request);
            return result.Match<IResult>(
                onSuccess: activity => Results.Created($"/api/anonymous-tracking/activity/{activity.Id}", activity),
                onFailure: error => result.ToHttpResult()
            );
        }

        private static async Task<IResult> GetSearchAnalytics(
            string sessionToken,
            IAnonymousActivityService activityService)
        {
            var result = await activityService.GetSearchAnalyticsAsync(sessionToken);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetUserInterests(
            string sessionToken,
            IAnonymousInterestService interestService)
        {
            var result = await interestService.GetUserInterestProfileAsync(sessionToken);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetActivitySummary(
            string sessionToken,
            IAnonymousSessionService sessionService)
        {
            var result = await sessionService.GetActivitySummaryAsync(sessionToken);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetPopularSearches(
            IAnonymousActivityService activityService,
            int limit = 20)
        {
            var result = await activityService.GetPopularSearchQueriesAsync(limit);
            return result.ToHttpResult();
        }
    }
}