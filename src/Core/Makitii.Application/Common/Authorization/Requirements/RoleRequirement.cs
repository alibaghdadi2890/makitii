using Microsoft.AspNetCore.Authorization;

namespace Makitii.Application.Common.Authorization.Requirements
{
    public class RoleRequirement : IAuthorizationRequirement
    {
        public string[] RequiredRoles { get; }

        public RoleRequirement(params string[] requiredRoles)
        {
            RequiredRoles = requiredRoles ?? throw new ArgumentNullException(nameof(requiredRoles));
        }
    }
}