using Carter;
using FluentValidation;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Application.Features.Organizations.Services;
using Makitii.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Makitii.Admin.API.Features.Organizations
{
    public class OrganizationsAdminModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/admin/organizations")
                .WithTags("Admin - Organizations")
                .RequireAuthorization(Policies.Admin);

            // List all organizations
            group.MapGet("/", GetAllOrganizations)
                .WithName("GetAllOrganizationsForAdmin")
                .WithSummary("Get all organizations")
                .WithDescription("Retrieves paginated list of organizations with filtering and sorting options");

            // Get specific organization
            group.MapGet("/{id:guid}", GetOrganizationById)
                .WithName("GetOrganizationForAdmin")
                .WithSummary("Get organization by ID")
                .WithDescription("Retrieves a specific organization by its ID with all details including members");

            // Create organization directly (admin)
            group.MapPost("/", CreateOrganization)
                .WithName("CreateOrganizationForAdmin")
                .WithSummary("Create organization")
                .WithDescription("Creates a new organization directly (admin only)");

            // Update organization
            group.MapPut("/{id:guid}", UpdateOrganization)
                .WithName("UpdateOrganizationForAdmin")
                .WithSummary("Update organization")
                .WithDescription("Updates an existing organization");

            // Delete organization
            group.MapDelete("/{id:guid}", DeleteOrganization)
                .WithName("DeleteOrganizationForAdmin")
                .WithSummary("Delete organization")
                .WithDescription("Permanently deletes an organization and all associated data");

            // Get organization members
            group.MapGet("/{id:guid}/members", GetOrganizationMembers)
                .WithName("GetOrganizationMembersForAdmin")
                .WithSummary("Get organization members")
                .WithDescription("Retrieves all members of a specific organization");

            // Add member to organization
            group.MapPost("/{id:guid}/members", AddOrganizationMember)
                .WithName("AddOrganizationMemberForAdmin")
                .WithSummary("Add organization member")
                .WithDescription("Adds a new member to an organization");

            // Update member role
            group.MapPut("/{organizationId:guid}/members/{userId:guid}/role", UpdateMemberRole)
                .WithName("UpdateMemberRoleForAdmin")
                .WithSummary("Update member role")
                .WithDescription("Updates a member's role in an organization");

            // Remove member from organization
            group.MapDelete("/{organizationId:guid}/members/{userId:guid}", RemoveOrganizationMember)
                .WithName("RemoveOrganizationMemberForAdmin")
                .WithSummary("Remove organization member")
                .WithDescription("Removes a member from an organization");

            // Get organization statistics
            group.MapGet("/statistics", GetOrganizationStatistics)
                .WithName("GetOrganizationStatisticsForAdmin")
                .WithSummary("Get organization statistics")
                .WithDescription("Retrieves comprehensive organization statistics for admin dashboard");
        }

        private static async Task<IResult> GetAllOrganizations(
            IOrganizationService organizationService,
            int page = 1,
            int limit = 20,
            string? search = null,
            OrganizationStatus? status = null,
            string? city = null,
            string? country = null,
            string? sortBy = null,
            string? sortOrder = "desc")
        {
            var result = await organizationService.GetPaginatedAsync(
                page, limit, search, status, city, country, sortBy, sortOrder);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetOrganizationById(
            Guid id,
            IOrganizationService organizationService)
        {
            var result = await organizationService.GetByIdAsync(id);
            return result.ToHttpResult();
        }

        private static async Task<IResult> CreateOrganization(
            CreateOrganizationRequest request,
            IOrganizationService organizationService,
            IValidator<CreateOrganizationRequest> validator,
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

            var result = await organizationService.CreateAsync(request, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> UpdateOrganization(
            Guid id,
            UpdateOrganizationRequest request,
            IOrganizationService organizationService,
            IValidator<UpdateOrganizationRequest> validator,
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

            var result = await organizationService.UpdateAsync(id, request, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> DeleteOrganization(
            Guid id,
            IOrganizationService organizationService,
            HttpContext context)
        {
            // Get admin ID from current user
            var adminId = context.User.GetUserId() ?? "system";

            var result = await organizationService.DeleteAsync(id, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetOrganizationMembers(
            Guid id,
            IOrganizationService organizationService)
        {
            var result = await organizationService.GetMembersAsync(id);
            return result.ToHttpResult();
        }

        private static async Task<IResult> AddOrganizationMember(
            Guid id,
            AddMemberRequest request,
            IOrganizationService organizationService,
            IValidator<AddMemberRequest> validator,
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

            var result = await organizationService.AddMemberAsync(id, request, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> UpdateMemberRole(
            Guid organizationId,
            Guid userId,
            OrganizationMemberRole newRole,
            IOrganizationService organizationService,
            HttpContext context)
        {
            // Validate role
            if (!Enum.IsDefined(typeof(OrganizationMemberRole), newRole))
            {
                return Results.BadRequest(new { error = "Invalid role specified" });
            }

            // Prevent owner role changes through this endpoint
            if (newRole == OrganizationMemberRole.Owner)
            {
                return Results.BadRequest(new { error = "Owner role cannot be assigned through this endpoint" });
            }

            // Get admin ID from current user
            var adminId = context.User.GetUserId() ?? "system";

            var result = await organizationService.UpdateMemberRoleAsync(organizationId, userId, newRole, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> RemoveOrganizationMember(
            Guid organizationId,
            Guid userId,
            IOrganizationService organizationService,
            HttpContext context)
        {
            // Get admin ID from current user
            var adminId = context.User.GetUserId() ?? "system";

            var result = await organizationService.RemoveMemberAsync(organizationId, userId, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetOrganizationStatistics(
            IOrganizationService organizationService)
        {
            var result = await organizationService.GetStatisticsAsync();
            return result.ToHttpResult();
        }
    }
}