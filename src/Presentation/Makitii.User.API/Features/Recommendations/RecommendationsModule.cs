using Carter;
using Microsoft.AspNetCore.Mvc;
using Makitii.Application.Features.Recommendations.Services;
using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Application.Common.Extensions;

namespace Makitii.User.API.Features.Recommendations
{
    public class RecommendationsModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/recommendations")
                .WithTags("Recommendations")
                .WithOpenApi();

            group.MapPost("/", GetRecommendations)
                .WithName("GetRecommendations")
                .WithSummary("Get personalized recommendations")
                .WithDescription("Returns personalized ad recommendations based on user behavior, preferences, and location")
                .AllowAnonymous();

            group.MapGet("/similar/{adId:guid}", GetSimilarAds)
                .WithName("GetSimilarAds")
                .WithSummary("Get ads similar to a specific ad")
                .WithDescription("Returns ads that are similar to the specified ad based on content analysis")
                .AllowAnonymous();

            group.MapPost("/location", GetRecommendationsByLocation)
                .WithName("GetRecommendationsByLocation")
                .WithSummary("Get recommendations by location")
                .WithDescription("Returns ad recommendations based on geographic location and proximity")
                .AllowAnonymous();

            // A/B Testing endpoints
            group.MapGet("/ab-tests", GetActiveTests)
                .WithName("GetActiveABTests")
                .WithSummary("Get active A/B tests")
                .WithDescription("Returns list of active A/B tests for recommendations")
                .AllowAnonymous();

            group.MapPost("/ab-tests/{testId}/metrics", GetTestMetrics)
                .WithName("GetABTestMetrics")
                .WithSummary("Get A/B test metrics")
                .WithDescription("Returns performance metrics for a specific A/B test")
                .AllowAnonymous();

            group.MapPost("/ab-tests/events", RecordTestEvent)
                .WithName("RecordABTestEvent")
                .WithSummary("Record A/B test event")
                .WithDescription("Records an A/B test event for analytics (e.g., recommendation clicked)")
                .AllowAnonymous();
        }

        private static async Task<IResult> GetRecommendations(
            [FromBody] RecommendationRequest request,
            [FromServices] IRecommendationService recommendationService)
        {
            var result = await recommendationService.GetRecommendationsAsync(request);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetSimilarAds(
            [FromRoute] Guid adId,
            [FromServices] IRecommendationService recommendationService,
            [FromQuery] int limit = 10)
        {
            if (limit <= 0 || limit > 50)
            {
                return Results.BadRequest("Limit must be between 1 and 50");
            }

            var result = await recommendationService.GetSimilarAdsAsync(adId, limit);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetRecommendationsByLocation(
            [FromBody] LocationRecommendationRequest request,
            [FromServices] IRecommendationService recommendationService)
        {
            if (request.RadiusKm <= 0 || request.RadiusKm > 200)
            {
                return Results.BadRequest("Radius must be between 1 and 200 kilometers");
            }

            if (request.Limit <= 0 || request.Limit > 50)
            {
                return Results.BadRequest("Limit must be between 1 and 50");
            }

            var result = await recommendationService.GetRecommendationsByLocationAsync(
                request.Latitude, 
                request.Longitude, 
                request.RadiusKm, 
                request.Limit);

            return result.ToHttpResult();
        }

        private static async Task<IResult> GetActiveTests(
            [FromServices] IRecommendationABTestingService abTestingService)
        {
            var result = await abTestingService.GetActiveTestsAsync();
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetTestMetrics(
            [FromRoute] string testId,
            [FromServices] IRecommendationABTestingService abTestingService)
        {
            var result = await abTestingService.GetTestMetricsAsync(testId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> RecordTestEvent(
            [FromBody] TestEventData eventData,
            [FromServices] IRecommendationABTestingService abTestingService)
        {
            var result = await abTestingService.RecordTestEventAsync(eventData);
            return result.ToHttpResult();
        }
    }

    public class LocationRecommendationRequest
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int RadiusKm { get; set; } = 25;
        public int Limit { get; set; } = 10;
    }
}