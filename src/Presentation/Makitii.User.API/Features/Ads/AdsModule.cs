using Carter;
using FluentValidation;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Ads.DTOs;
using Makitii.Application.Features.Ads.Services;
using Microsoft.AspNetCore.Authorization;

namespace Makitii.User.API.Features.Ads
{
    public class AdsModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/ads")
                .WithTags("Ads");

            // Public endpoints (no authentication required)
            group.MapGet("/", GetAds)
                .WithName("GetAds")
                .WithSummary("Browse all ads")
                .WithDescription("Retrieves all active ads with optional filtering and pagination")
                .AllowAnonymous();

            group.MapGet("/{id:guid}", GetAdById)
                .WithName("GetAdById")
                .WithSummary("Get ad by ID")
                .WithDescription("Retrieves a specific ad by its ID")
                .AllowAnonymous();

            group.MapGet("/slug/{slug}", GetAdBySlug)
                .WithName("GetAdBySlug")
                .WithSummary("Get ad by slug")
                .WithDescription("Retrieves a specific ad by its slug")
                .AllowAnonymous();

            group.MapGet("/category/{categoryId:guid}", GetAdsByCategory)
                .WithName("GetAdsByCategory")
                .WithSummary("Get ads by category")
                .WithDescription("Retrieves all active ads for a specific category")
                .AllowAnonymous();

            group.MapPost("/{id:guid}/views", TrackAdView)
                .WithName("TrackAdView")
                .WithSummary("Track ad view")
                .WithDescription("Tracks ad view with optional anonymous session data for analytics and personalized recommendations")
                .AllowAnonymous();

            // User endpoints (authentication required)
            var userGroup = group.MapGroup("/user")
                .RequireAuthorization();

            userGroup.MapPost("/", CreateAd)
                .WithName("CreateAd")
                .WithSummary("Create a new ad")
                .WithDescription("Creates a new ad with properties aligned to the selected category");

            userGroup.MapGet("/", GetUserAds)
                .WithName("GetUserAds")
                .WithSummary("Get user's ads")
                .WithDescription("Retrieves all ads created by the authenticated user");

            userGroup.MapPut("/{id:guid}", UpdateAd)
                .WithName("UpdateAd")
                .WithSummary("Update an ad")
                .WithDescription("Updates an existing ad (only draft and pending ads can be updated)");

            userGroup.MapPost("/{id:guid}/publish", PublishAd)
                .WithName("PublishAd")
                .WithSummary("Publish an ad")
                .WithDescription("Publishes a draft ad for approval");

            userGroup.MapDelete("/{id:guid}", DeleteAd)
                .WithName("DeleteAd")
                .WithSummary("Delete an ad")
                .WithDescription("Deletes an ad (only your own ads)");
        }

        private static async Task<IResult> GetAds(
            IAdService adService,
            string? query = null,
            Guid? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? city = null,
            string? country = null,
            int page = 1,
            int limit = 12,
            string? sortBy = "created",
            string? sortOrder = "desc",
            CancellationToken ct = default)
        {
            var result = await adService.GetAdsAsync(
                query, categoryId, minPrice, maxPrice, city, country, 
                page, limit, sortBy, sortOrder, ct);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetAdById(
            Guid id,
            IAdService adService,
            CancellationToken ct)
        {
            var result = await adService.GetAdByIdAsync(id, ct);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetAdBySlug(
            string slug,
            IAdService adService,
            CancellationToken ct)
        {
            var result = await adService.GetAdBySlugAsync(slug, ct);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetAdsByCategory(
            Guid categoryId,
            IAdService adService,
            CancellationToken ct)
        {
            var result = await adService.GetAdsByCategoryAsync(categoryId, ct);
            return result.ToHttpResult();
        }


        private static async Task<IResult> CreateAd(
            CreateAdRequest request,
            IAdService adService,
            ICurrentUserService currentUserService,
            IValidator<CreateAdRequest> validator,
            CancellationToken ct)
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

            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            var result = await adService.CreateAdAsync(request, userId.Value, ct);
            return result.Match<IResult>(
                onSuccess: ad => Results.Created($"/api/ads/{ad.Id}", ad),
                onFailure: error => result.ToHttpResult()
            );
        }

        private static async Task<IResult> GetUserAds(
            IAdService adService,
            ICurrentUserService currentUserService,
            CancellationToken ct)
        {
            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var result = await adService.GetUserAdsAsync(userId.Value, ct);
            return result.ToHttpResult();
        }

        private static async Task<IResult> UpdateAd(
            Guid id,
            UpdateAdRequest request,
            IAdService adService,
            ICurrentUserService currentUserService,
            IValidator<UpdateAdRequest> validator,
            CancellationToken ct)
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

            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var result = await adService.UpdateAdAsync(id, request, userId.Value, ct);
            return result.ToHttpResult();
        }

        private static async Task<IResult> PublishAd(
            Guid id,
            IAdService adService,
            ICurrentUserService currentUserService,
            CancellationToken ct)
        {
            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var result = await adService.PublishAdAsync(id, userId.Value, ct);
            return result.ToHttpResult();
        }

        private static async Task<IResult> DeleteAd(
            Guid id,
            IAdService adService,
            ICurrentUserService currentUserService,
            CancellationToken ct)
        {
            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var result = await adService.DeleteAdAsync(id, userId.Value, ct);
            return result.ToHttpResult();
        }

        private static async Task<IResult> TrackAdView(
            Guid id,
            TrackAdViewRequest? request,
            IAdService adService,
            HttpContext context,
            CancellationToken ct)
        {
            // If no tracking data provided, use simple view increment with IP
            if (request == null || IsEmptyTrackingRequest(request))
            {
                var ipAddress = context.Connection.RemoteIpAddress?.ToString();
                var result = await adService.IncrementViewCountAsync(id, ipAddress, ct);
                return result.ToHttpResult();
            }

            // Enrich request with context data if not provided
            if (string.IsNullOrEmpty(request.IpAddress))
            {
                request.IpAddress = context.Connection.RemoteIpAddress?.ToString();
            }
            
            if (string.IsNullOrEmpty(request.UserAgent))
            {
                request.UserAgent = context.Request.Headers.UserAgent.ToString();
            }

            var trackingResult = await adService.TrackAdViewAsync(id, request, ct);
            return trackingResult.ToHttpResult();
        }

        private static bool IsEmptyTrackingRequest(TrackAdViewRequest request)
        {
            return string.IsNullOrEmpty(request.SessionToken) &&
                   string.IsNullOrEmpty(request.IpAddress) &&
                   string.IsNullOrEmpty(request.UserAgent) &&
                   string.IsNullOrEmpty(request.Country) &&
                   string.IsNullOrEmpty(request.City) &&
                   string.IsNullOrEmpty(request.Region) &&
                   string.IsNullOrEmpty(request.ReferrerUrl) &&
                   string.IsNullOrEmpty(request.PageUrl) &&
                   !request.DwellTimeSeconds.HasValue;
        }
    }
}