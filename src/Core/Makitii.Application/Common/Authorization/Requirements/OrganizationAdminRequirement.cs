using Microsoft.AspNetCore.Authorization;

namespace Makitii.Application.Common.Authorization.Requirements
{
    /// <summary>
    /// Requires user to be an Admin or Owner of the specified organization
    /// </summary>
    public class OrganizationAdminRequirement : IAuthorizationRequirement
    {
        public Guid OrganizationId { get; }

        public OrganizationAdminRequirement(Guid organizationId)
        {
            OrganizationId = organizationId;
        }
    }
}