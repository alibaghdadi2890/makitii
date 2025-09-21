using Carter;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Features.Categories.Services;
using Makitii.Application.Features.AnonymousTracking.Services;
using Makitii.Application.Features.AnonymousTracking.DTOs;

namespace Makitii.User.API.Features.Categories
{
    public class CategoriesModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/categories")
                .WithTags("Categories")
                .AllowAnonymous();

            // Public category endpoints
            group.MapGet("/", GetAllCategories)
                .WithName("GetAllCategories")
                .WithSummary("Get all categories")
                .WithDescription("Retrieves all active categories");

            group.MapGet("/root", GetRootCategories)
                .WithName("GetRootCategories")
                .WithSummary("Get root categories")
                .WithDescription("Retrieves all root-level categories");

            group.MapGet("/{id:guid}", GetCategoryById)
                .WithName("GetCategoryById")
                .WithSummary("Get category by ID")
                .WithDescription("Retrieves a specific category by ID");

            group.MapGet("/slug/{slug}", GetCategoryBySlug)
                .WithName("GetCategoryBySlug")
                .WithSummary("Get category by slug")
                .WithDescription("Retrieves a specific category by slug");

            group.MapGet("/{parentId:guid}/subcategories", GetSubCategories)
                .WithName("GetSubCategories")
                .WithSummary("Get subcategories")
                .WithDescription("Retrieves subcategories for a parent category");

            // Category browsing with anonymous tracking
            group.MapPost("/{id:guid}/browse", BrowseCategory)
                .WithName("BrowseCategory")
                .WithSummary("Browse category with tracking")
                .WithDescription("Tracks category browsing behavior for anonymous users");
        }

        private static async Task<IResult> GetAllCategories(
            ICategoryService categoryService)
        {
            var result = await categoryService.GetAllCategoriesAsync(includeInactive: false);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetRootCategories(
            ICategoryService categoryService)
        {
            var result = await categoryService.GetRootCategoriesAsync(includeInactive: false);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetCategoryById(
            Guid id,
            ICategoryService categoryService)
        {
            var result = await categoryService.GetCategoryByIdAsync(id);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetCategoryBySlug(
            string slug,
            ICategoryService categoryService)
        {
            var result = await categoryService.GetCategoryBySlugAsync(slug);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetSubCategories(
            Guid parentId,
            ICategoryService categoryService)
        {
            var result = await categoryService.GetSubCategoriesAsync(parentId, includeInactive: false);
            return result.ToHttpResult();
        }

        private static async Task<IResult> BrowseCategory(
            Guid id,
            BrowseCategoryRequest request,
            ICategoryService categoryService,
            IAnonymousActivityService activityService,
            IAnonymousInterestService interestService,
            HttpContext context)
        {
            // First verify category exists
            var categoryResult = await categoryService.GetCategoryByIdAsync(id);
            if (!categoryResult.IsSuccess)
            {
                return categoryResult.ToHttpResult();
            }

            // Set the category ID from the route parameter
            request.CategoryId = id;

            // Enrich with context data
            request.IpAddress ??= context.Connection.RemoteIpAddress?.ToString();
            request.UserAgent ??= context.Request.Headers.UserAgent.ToString();
            request.PageUrl ??= $"/categories/{categoryResult.Value.Slug}";
            request.ReferrerUrl ??= context.Request.Headers.Referer.ToString();

            // Track the category browse activity
            var trackingResult = await activityService.TrackCategoryBrowseAsync(request);
            
            // Update interest scores if we have a valid session
            var interestUpdated = false;
            if (!string.IsNullOrEmpty(request.SessionToken) && trackingResult.IsSuccess)
            {
                // Calculate interest score based on dwell time
                var interestIncrement = 1.5m; // Base score for category browse
                if (request.DwellTimeSeconds.HasValue)
                {
                    // Bonus score based on dwell time (longer time = higher interest)
                    var dwellBonus = Math.Min(request.DwellTimeSeconds.Value / 30.0m, 5.0m); // Max 5 bonus points
                    interestIncrement += dwellBonus;
                }

                var interestRequest = new UpdateInterestRequest
                {
                    SessionToken = request.SessionToken,
                    CategoryId = id,
                    ScoreIncrement = interestIncrement
                };

                var interestResult = await interestService.UpdateInterestAsync(interestRequest);
                interestUpdated = interestResult.IsSuccess;
            }
            
            // Return category data with tracking and interest update confirmation
            return Results.Ok(new
            {
                Category = categoryResult.Value,
                Tracked = trackingResult.IsSuccess,
                InterestUpdated = interestUpdated,
                SessionToken = request.SessionToken,
                Activity = trackingResult.IsSuccess ? trackingResult.Value : null,
                InterestScore = interestUpdated ? "Updated" : "Not updated"
            });
        }
    }
}