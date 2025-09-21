using Carter;
using FluentValidation;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Application.Features.AnonymousTracking.Services;

namespace Makitii.User.API.Features.AnonymousTracking
{
    public class InterestTrackingModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/interests")
                .WithTags("Interest Tracking")
                .AllowAnonymous();

            // Interest management
            group.MapPost("/update", UpdateInterest)
                .WithName("UpdateInterest")
                .WithSummary("Update category interest")
                .WithDescription("Updates interest score for a specific category");

            group.MapPost("/recalculate/{sessionToken}", RecalculateInterests)
                .WithName("RecalculateInterests")
                .WithSummary("Recalculate interest scores")
                .WithDescription("Recalculates all interest scores for an anonymous session");

            // Interest analytics
            group.MapGet("/profile/{sessionToken}", GetInterestProfile)
                .WithName("GetInterestProfile")
                .WithSummary("Get user interest profile")
                .WithDescription("Returns comprehensive interest profile for anonymous user");

            group.MapGet("/top/{sessionToken}", GetTopInterests)
                .WithName("GetTopInterests")
                .WithSummary("Get top interests")
                .WithDescription("Returns top category interests for anonymous user");

            group.MapGet("/affinity/{sessionToken}", GetCategoryAffinity)
                .WithName("GetCategoryAffinity")
                .WithSummary("Get category affinity scores")
                .WithDescription("Returns category affinity scores for recommendations");

            group.MapGet("/similar-users/{sessionToken}", GetSimilarUsers)
                .WithName("GetSimilarUsers")
                .WithSummary("Get similar users")
                .WithDescription("Returns anonymous sessions with similar interests");

            // Interest insights
            group.MapGet("/trends/{sessionToken}", GetInterestTrends)
                .WithName("GetInterestTrends")
                .WithSummary("Get interest trends")
                .WithDescription("Returns interest trends and patterns over time");
        }

        private static async Task<IResult> UpdateInterest(
            UpdateInterestRequest request,
            IAnonymousInterestService interestService,
            IValidator<UpdateInterestRequest> validator)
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

            var result = await interestService.UpdateInterestAsync(request);
            return result.Match<IResult>(
                onSuccess: interest => Results.Ok(interest),
                onFailure: error => result.ToHttpResult()
            );
        }

        private static async Task<IResult> RecalculateInterests(
            string sessionToken,
            IAnonymousInterestService interestService)
        {
            var result = await interestService.RecalculateInterestScoresAsync(sessionToken);
            if (result.IsSuccess)
            {
                return Results.Ok(new { message = "Interest scores recalculated successfully", sessionToken });
            }
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetInterestProfile(
            string sessionToken,
            IAnonymousInterestService interestService)
        {
            var result = await interestService.GetUserInterestProfileAsync(sessionToken);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetTopInterests(
            string sessionToken,
            IAnonymousInterestService interestService,
            int limit = 10)
        {
            var result = await interestService.GetTopInterestsAsync(sessionToken, limit);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetCategoryAffinity(
            string sessionToken,
            IAnonymousInterestService interestService)
        {
            var result = await interestService.GetCategoryAffinityScoresAsync(sessionToken);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetSimilarUsers(
            string sessionToken,
            IAnonymousInterestService interestService,
            int limit = 20)
        {
            var result = await interestService.GetSimilarUsersAsync(sessionToken, limit);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetInterestTrends(
            string sessionToken,
            IAnonymousActivityService activityService,
            IAnonymousInterestService interestService)
        {
            // Get both activity trends and interest evolution
            var activitiesResult = await activityService.GetCategorySearchStatsAsync(sessionToken);
            var interestsResult = await interestService.GetTopInterestsAsync(sessionToken, 20);

            if (!activitiesResult.IsSuccess || !interestsResult.IsSuccess)
            {
                return Results.BadRequest(new { 
                    error = "Failed to retrieve trends data",
                    activityError = activitiesResult.Error,
                    interestError = interestsResult.Error
                });
            }

            var trends = new
            {
                SessionToken = sessionToken,
                CategoryActivities = activitiesResult.Value,
                TopInterests = interestsResult.Value,
                TrendingSuggestions = interestsResult.Value
                    .OrderByDescending(i => i.InterestScore)
                    .Take(5)
                    .Select(i => new
                    {
                        i.CategoryId,
                        i.CategoryName,
                        i.InterestScore,
                        TrendDirection = i.InteractionCount > 5 ? "rising" : "stable",
                        Recommendation = i.InterestScore > 10 ? "high" : i.InterestScore > 5 ? "medium" : "low"
                    })
                    .ToList()
            };

            return Results.Ok(trends);
        }
    }
}