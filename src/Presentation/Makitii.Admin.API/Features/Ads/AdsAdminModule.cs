using Carter;
using FluentValidation;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Ads.DTOs;
using Makitii.Application.Features.Ads.Services;
using Microsoft.AspNetCore.Authorization;

namespace Makitii.Admin.API.Features.Ads
{
    public class AdsAdminModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/admin/ads")
                .WithTags("Admin - Ads")
                .RequireAuthorization(Policies.Admin);

            // List all ads for admin
            group.MapGet("/", GetAllAds)
                .WithName("GetAllAdsForAdmin")
                .WithSummary("Get all ads for admin")
                .WithDescription("Retrieves paginated list of all ads with filtering and sorting options for admin");

            // Get specific ad for admin
            group.MapGet("/{id:guid}", GetAdById)
                .WithName("GetAdForAdmin")
                .WithSummary("Get ad by ID for admin")
                .WithDescription("Retrieves a specific ad by its ID with all admin details");

            // Get ads by user ID
            group.MapGet("/user/{userId:guid}", GetAdsByUserId)
                .WithName("GetAdsByUserIdForAdmin")
                .WithSummary("Get ads by user ID for admin")
                .WithDescription("Retrieves all ads for a specific user for admin view");

            // Update ad status (approve/reject)
            group.MapPut("/{id:guid}/status", UpdateAdStatus)
                .WithName("UpdateAdStatusForAdmin")
                .WithSummary("Update ad status")
                .WithDescription("Approves, rejects, or changes the status of an ad");

            // Delete ad
            group.MapDelete("/{id:guid}", DeleteAd)
                .WithName("DeleteAdForAdmin")
                .WithSummary("Delete ad")
                .WithDescription("Permanently deletes an ad");

            // Get ad statistics
            group.MapGet("/statistics", GetAdStatistics)
                .WithName("GetAdStatisticsForAdmin")
                .WithSummary("Get ad statistics")
                .WithDescription("Retrieves comprehensive ad statistics for admin dashboard");

            // Create ad on behalf of organization
            group.MapPost("/organizations/{organizationId:guid}", CreateOrganizationAd)
                .WithName("CreateOrganizationAdForAdmin")
                .WithSummary("Create ad on behalf of organization")
                .WithDescription("Creates a new ad on behalf of an organization (admin only)");
        }

        private static async Task<IResult> GetAllAds(
            IAdminService adminService,
            int page = 1,
            int limit = 20,
            string? search = null,
            string? status = null,
            string? categoryId = null,
            string? userId = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            string? fromDate = null,
            string? toDate = null,
            bool includeDeleted = false)
        {
            var request = new AdminAdListRequest
            {
                Page = page,
                Limit = limit,
                Search = search,
                Status = string.IsNullOrWhiteSpace(status) ? null : Enum.Parse<Domain.Enums.AdStatus>(status, true),
                CategoryId = string.IsNullOrWhiteSpace(categoryId) ? null : Guid.Parse(categoryId),
                UserId = string.IsNullOrWhiteSpace(userId) ? null : Guid.Parse(userId),
                SortBy = sortBy,
                SortOrder = sortOrder,
                FromDate = string.IsNullOrWhiteSpace(fromDate) ? null : DateTime.Parse(fromDate),
                ToDate = string.IsNullOrWhiteSpace(toDate) ? null : DateTime.Parse(toDate),
                IncludeDeleted = includeDeleted
            };

            var result = await adminService.GetAllAdsForAdminAsync(request);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetAdById(
            Guid id,
            IAdminService adminService)
        {
            var result = await adminService.GetAdForAdminAsync(id);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetAdsByUserId(
            Guid userId,
            IAdminService adminService)
        {
            var result = await adminService.GetAdsByUserIdAsync(userId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> UpdateAdStatus(
            Guid id,
            UpdateAdStatusRequest request,
            IAdminService adminService,
            IValidator<UpdateAdStatusRequest> validator,
            HttpContext context)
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

            // Get admin ID from current user
            var adminId = context.User.GetUserId() ?? "system";

            var result = await adminService.UpdateAdStatusAsync(id, request, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> DeleteAd(
            Guid id,
            IAdminService adminService,
            HttpContext context)
        {
            // Get admin ID from current user
            var adminId = context.User.GetUserId() ?? "system";

            var result = await adminService.DeleteAdAsync(id, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetAdStatistics(
            IAdminService adminService)
        {
            var result = await adminService.GetAdStatisticsAsync();
            return result.ToHttpResult();
        }

        private static async Task<IResult> CreateOrganizationAd(
            Guid organizationId,
            CreateAdRequest request,
            IAdService adService,
            IValidator<CreateAdRequest> validator,
            ICurrentUserService currentUserService)
        {

            // Set the organization ID from the route parameter
            request.OrganizationId = organizationId;

            // Validate the request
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


            // Get the current admin user ID to create the ad on behalf of the organization
            var adminUserId = await currentUserService.GetApplicationUserIdAsync();
            if (adminUserId == null)
            {
                return Results.Unauthorized();
            }

            var result = await adService.CreateOrganizationAdAsync(request, organizationId, adminUserId.Value);
            return result.ToHttpResult();
        }
    }
}