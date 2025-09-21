using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Makitii.Application.Common.Authorization.Requirements;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Common;

namespace Makitii.Application.Common.Authorization.Extensions
{
    public static class OrganizationAuthorizationExtensions
    {
        /// <summary>
        /// Checks if the current user is a member of the specified organization
        /// </summary>
        public static async Task<Result> RequireOrganizationMembershipAsync(
            this IAuthorizationService authorizationService,
            HttpContext httpContext,
            Guid organizationId)
        {
            var requirement = new OrganizationMembershipRequirement(organizationId);
            var authResult = await authorizationService.AuthorizeAsync(
                httpContext.User, 
                null, 
                requirement);

            if (!authResult.Succeeded)
            {
                return Result.Failure("User is not a member of this organization");
            }

            return Result.Success();
        }

        /// <summary>
        /// Checks if the current user is an admin or owner of the specified organization
        /// </summary>
        public static async Task<Result> RequireOrganizationAdminAsync(
            this IAuthorizationService authorizationService,
            HttpContext httpContext,
            Guid organizationId)
        {
            var requirement = new OrganizationAdminRequirement(organizationId);
            var authResult = await authorizationService.AuthorizeAsync(
                httpContext.User, 
                null, 
                requirement);

            if (!authResult.Succeeded)
            {
                return Result.Failure("User does not have admin rights for this organization");
            }

            return Result.Success();
        }

        /// <summary>
        /// Manual check for organization membership (for use in services)
        /// </summary>
        public static async Task<Result> CheckOrganizationMembershipAsync(
            this IOrganizationRepository organizationRepository,
            ICurrentUserService currentUserService,
            Guid organizationId)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result.Failure("User is not authenticated");
            }

            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (!userId.HasValue)
            {
                return Result.Failure("User ID not found");
            }

            // System admins have access to all organizations
            var userRoles = currentUserService.GetRoles().ToList();
            if (userRoles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase) || 
                userRoles.Contains(Roles.SuperAdmin, StringComparer.OrdinalIgnoreCase))
            {
                return Result.Success();
            }

            // Check organization membership
            var isMember = await organizationRepository.IsUserMemberAsync(organizationId, userId.Value);
            if (!isMember)
            {
                return Result.Failure("User is not a member of this organization");
            }

            return Result.Success();
        }

        /// <summary>
        /// Manual check for organization admin rights (for use in services)
        /// </summary>
        public static async Task<Result> CheckOrganizationAdminAsync(
            this IOrganizationRepository organizationRepository,
            ICurrentUserService currentUserService,
            Guid organizationId)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result.Failure("User is not authenticated");
            }

            var userId = await currentUserService.GetApplicationUserIdAsync();
            if (!userId.HasValue)
            {
                return Result.Failure("User ID not found");
            }

            // System admins have access to all organizations
            var userRoles = currentUserService.GetRoles().ToList();
            if (userRoles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase) || 
                userRoles.Contains(Roles.SuperAdmin, StringComparer.OrdinalIgnoreCase))
            {
                return Result.Success();
            }

            // Check organization admin role
            var userRole = await organizationRepository.GetUserRoleAsync(organizationId, userId.Value);
            if (userRole != Domain.Enums.OrganizationMemberRole.Owner && 
                userRole != Domain.Enums.OrganizationMemberRole.Admin)
            {
                return Result.Failure("User does not have admin rights for this organization");
            }

            return Result.Success();
        }
    }
}