using Microsoft.AspNetCore.Authorization;
using Makitii.Application.Common.Authorization.Requirements;
using Makitii.Application.Common.Interfaces;

namespace Makitii.Application.Common.Authorization.Handlers
{
    public class RoleRequirementHandler : AuthorizationHandler<RoleRequirement>
    {
        private readonly ICurrentUserService _currentUserService;

        public RoleRequirementHandler(ICurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context, 
            RoleRequirement requirement)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                context.Fail();
                return Task.CompletedTask;
            }

            var userRoles = _currentUserService.GetRoles().ToList();
            
            if (requirement.RequiredRoles.Any(role => 
                userRoles.Contains(role, StringComparer.OrdinalIgnoreCase)))
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }

            return Task.CompletedTask;
        }
    }
}