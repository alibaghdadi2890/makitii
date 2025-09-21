using Microsoft.AspNetCore.Authorization;

namespace Makitii.Application.Common.Authorization.Requirements
{
    public class OrganizationMembershipRequirement : IAuthorizationRequirement
    {
        public Guid OrganizationId { get; }

        public OrganizationMembershipRequirement(Guid organizationId)
        {
            OrganizationId = organizationId;
        }
    }
}