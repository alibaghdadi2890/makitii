using Microsoft.AspNetCore.Authorization;
using Makitii.Application.Common.Authorization.Requirements;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Enums;

namespace Makitii.Application.Common.Authorization.Handlers
{
    public class OrganizationAdminHandler : AuthorizationHandler<OrganizationAdminRequirement>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository _organizationRepository;

        public OrganizationAdminHandler(
            ICurrentUserService currentUserService,
            IOrganizationRepository organizationRepository)
        {
            _currentUserService = currentUserService;
            _organizationRepository = organizationRepository;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context, 
            OrganizationAdminRequirement requirement)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                context.Fail();
                return;
            }

            var userId = await _currentUserService.GetApplicationUserIdAsync();
            if (!userId.HasValue)
            {
                context.Fail();
                return;
            }

            // Check if user is a system admin (can manage any organization)
            var userRoles = _currentUserService.GetRoles().ToList();
            if (userRoles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase) || 
                userRoles.Contains(Roles.SuperAdmin, StringComparer.OrdinalIgnoreCase))
            {
                context.Succeed(requirement);
                return;
            }

            // Check if user is an organization admin or owner
            var memberRole = await _organizationRepository.GetUserRoleAsync(
                requirement.OrganizationId, 
                userId.Value);

            if (memberRole == OrganizationMemberRole.Owner || 
                memberRole == OrganizationMemberRole.Admin)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }
        }
    }
}