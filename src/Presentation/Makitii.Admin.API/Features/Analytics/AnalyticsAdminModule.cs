using Carter;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Features.Ads.Services;
using Makitii.Application.Features.Analytics.DTOs;
using Makitii.Application.Features.Users.Services;
using Microsoft.AspNetCore.Authorization;

namespace Makitii.Admin.API.Features.Analytics
{
    public class AnalyticsAdminModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/admin/analytics")
                .WithTags("Admin - Analytics")
                .RequireAuthorization(Policies.Admin);

            // Get overview analytics (combined ads and users stats)
            group.MapGet("/overview", GetAnalyticsOverview)
                .WithName("GetAnalyticsOverview")
                .WithSummary("Get analytics overview")
                .WithDescription("Retrieves comprehensive analytics overview including ads and users statistics");

            // Get ad analytics
            group.MapGet("/ads", GetAdAnalytics)
                .WithName("GetAdAnalytics")
                .WithSummary("Get ad analytics")
                .WithDescription("Retrieves detailed ad statistics and analytics");

            // Get user analytics
            group.MapGet("/users", GetUserAnalytics)
                .WithName("GetUserAnalytics")
                .WithSummary("Get user analytics")
                .WithDescription("Retrieves detailed user statistics and analytics");

            // Get category analytics (placeholder for future implementation)
            group.MapGet("/categories", GetCategoryAnalytics)
                .WithName("GetCategoryAnalytics")
                .WithSummary("Get category analytics")
                .WithDescription("Retrieves category usage statistics and analytics");

            // Get revenue analytics (placeholder for future implementation)
            group.MapGet("/revenue", GetRevenueAnalytics)
                .WithName("GetRevenueAnalytics")
                .WithSummary("Get revenue analytics")
                .WithDescription("Retrieves revenue and financial analytics");
        }

        private static async Task<IResult> GetAnalyticsOverview(
            IAdminService adminService,
            IAdminUserService adminUserService)
        {
            try
            {
                var adStatsResult = await adminService.GetAdStatisticsAsync();
                var userStatsResult = await adminUserService.GetUserStatisticsAsync();

                if (adStatsResult.IsFailure || userStatsResult.IsFailure)
                {
                    return Results.Problem("Failed to retrieve analytics data");
                }

                var overview = new AnalyticsOverviewDto
                {
                    AdStatistics = adStatsResult.Value,
                    UserStatistics = userStatsResult.Value,
                    GeneratedAt = DateTime.UtcNow
                };

                return Results.Ok(overview);
            }
            catch (Exception ex)
            {
                return Results.Problem($"Error retrieving analytics overview: {ex.Message}");
            }
        }

        private static async Task<IResult> GetAdAnalytics(
            IAdminService adminService)
        {
            var result = await adminService.GetAdStatisticsAsync();
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetUserAnalytics(
            IAdminUserService adminUserService)
        {
            var result = await adminUserService.GetUserStatisticsAsync();
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetCategoryAnalytics()
        {
            // Placeholder for category analytics
            // This would require implementing category-specific analytics
            await Task.CompletedTask;
            
            return Results.Ok(new
            {
                message = "Category analytics not yet implemented",
                totalCategories = 0,
                mostUsedCategories = new List<object>(),
                categoryUsageStats = new Dictionary<string, int>()
            });
        }

        private static async Task<IResult> GetRevenueAnalytics()
        {
            // Placeholder for revenue analytics
            // This would require implementing payment/revenue tracking
            await Task.CompletedTask;
            
            return Results.Ok(new
            {
                message = "Revenue analytics not yet implemented",
                totalRevenue = 0m,
                monthlyRevenue = 0m,
                revenueByCategory = new Dictionary<string, decimal>(),
                paymentStats = new Dictionary<string, int>()
            });
        }
    }
}