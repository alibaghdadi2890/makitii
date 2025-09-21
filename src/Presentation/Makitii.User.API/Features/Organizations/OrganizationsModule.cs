using Carter;
using FluentValidation;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Ads.Services;
using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Application.Features.Organizations.Services;
using Microsoft.AspNetCore.Authorization;

namespace Makitii.User.API.Features.Organizations
{
    public class OrganizationsModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var publicGroup = app.MapGroup("/api/organizations")
                .WithTags("Organizations");

            var authenticatedGroup = app.MapGroup("/api/organizations")
                .WithTags("Organizations")
                .RequireAuthorization(Policies.User);

            // Public endpoints - no authentication required
            publicGroup.MapGet("/{id:guid}", GetOrganizationById)
                .WithName("GetOrganizationById")
                .WithSummary("Get organization profile")
                .WithDescription("Retrieves public organization profile information")
                .AllowAnonymous();

            publicGroup.MapGet("/{id:guid}/ads", GetOrganizationAds)
                .WithName("GetOrganizationAds")
                .WithSummary("Get organization's ads")
                .WithDescription("Retrieves all active ads published by the organization")
                .AllowAnonymous();

            // Authenticated endpoints - require user authentication
            authenticatedGroup.MapPost("/requests", SubmitOrganizationRequest)
                .WithName("SubmitOrganizationRequest")
                .WithSummary("Submit organization request")
                .WithDescription("Submit a request to become an organization");

            authenticatedGroup.MapGet("/my-request", GetMyOrganizationRequest)
                .WithName("GetMyOrganizationRequest")
                .WithSummary("Get user's organization request")
                .WithDescription("Retrieves the current user's organization request status");

            authenticatedGroup.MapGet("/my-organizations", GetMyOrganizations)
                .WithName("GetMyOrganizations")
                .WithSummary("Get user's organization memberships")
                .WithDescription("Retrieves organizations where the user is a member");

            authenticatedGroup.MapGet("/{id:guid}/members", GetOrganizationMembers)
                .WithName("GetOrganizationMembersForUser")
                .WithSummary("Get organization members")
                .WithDescription("Retrieves organization members (only if user is a member of the organization)");

            authenticatedGroup.MapPut("/{id:guid}", UpdateOrganization)
                .WithName("UpdateOrganization")
                .WithSummary("Update organization")
                .WithDescription("Updates an organization (only organization admins/owners can update)");
        }

        private static async Task<IResult> GetOrganizationById(
            Guid id,
            IOrganizationService organizationService)
        {
            var result = await organizationService.GetByIdAsync(id);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetOrganizationAds(
            Guid id,
            IAdService adService,
            int page = 1,
            int limit = 20)
        {
            var result = await adService.GetOrganizationAdsAsync(id, page, limit);
            return result.ToHttpResult();
        }

        private static async Task<IResult> SubmitOrganizationRequest(
            CreateOrganizationRequestRequest request,
            IOrganizationRequestService requestService,
            IValidator<CreateOrganizationRequestRequest> validator,
            ICurrentUserService currentUserService,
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

            // Get user ID from current user service
            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            var result = await requestService.SubmitRequestAsync(userId.Value, request);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetMyOrganizationRequest(
            IOrganizationRequestService requestService,
            ICurrentUserService currentUserService)
        {
            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            var result = await requestService.GetByUserIdAsync(userId.Value);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetMyOrganizations(
            IOrganizationService organizationService,
            ICurrentUserService currentUserService)
        {
            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId is null)
            {
                return Results.NoContent();
            }

            var result = await organizationService.GetUserOrganizationsAsync(userId.Value);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetOrganizationMembers(
            Guid id,
            IOrganizationService organizationService,
            ICurrentUserService currentUserService)
        {
            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            // First check if user is a member of this organization
            var membershipResult = await organizationService.IsUserMemberAsync(id, userId.Value);
            if (membershipResult.IsFailure)
            {
                return Results.BadRequest(new { error = membershipResult.Error });
            }

            if (!membershipResult.Value)
            {
                return Results.Forbid();
            }

            // User is a member, return the members list
            var result = await organizationService.GetMembersAsync(id);
            return result.ToHttpResult();
        }

        private static async Task<IResult> UpdateOrganization(
            Guid id,
            UpdateOrganizationRequest request,
            IOrganizationService organizationService,
            IValidator<UpdateOrganizationRequest> validator,
            ICurrentUserService currentUserService)
        {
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

            // Get current user ID
            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            // Check if user can manage this organization (must be admin or owner)
            var canManageResult = await organizationService.CanUserManageOrganizationAsync(id, userId.Value);
            if (canManageResult.IsFailure)
            {
                return Results.BadRequest(new { error = canManageResult.Error });
            }

            if (!canManageResult.Value)
            {
                return Results.Forbid();
            }

            var updatedBy = userId.Value.ToString();

            // Update the organization
            var result = await organizationService.UpdateAsync(id, request, updatedBy);
            return result.ToHttpResult();
        }
    }
}