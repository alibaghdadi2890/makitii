using Microsoft.AspNetCore.Authorization;
using Makitii.Application.Common.Authorization.Requirements;
using Makitii.Application.Common.Interfaces;

namespace Makitii.Application.Common.Authorization.Handlers
{
    public class OrganizationMembershipHandler : AuthorizationHandler<OrganizationMembershipRequirement>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository _organizationRepository;

        public OrganizationMembershipHandler(
            ICurrentUserService currentUserService,
            IOrganizationRepository organizationRepository)
        {
            _currentUserService = currentUserService;
            _organizationRepository = organizationRepository;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context, 
            OrganizationMembershipRequirement requirement)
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

            // Check if user is a system admin (can access any organization)
            var userRoles = _currentUserService.GetRoles().ToList();
            if (userRoles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase) || 
                userRoles.Contains(Roles.SuperAdmin, StringComparer.OrdinalIgnoreCase))
            {
                context.Succeed(requirement);
                return;
            }

            // Check organization membership
            var isMember = await _organizationRepository.IsUserMemberAsync(
                requirement.OrganizationId, 
                userId.Value);

            if (isMember)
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