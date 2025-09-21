using Microsoft.AspNetCore.Authorization;

namespace Makitii.Application.Common.Authorization.Requirements
{
    public class AdOwnershipRequirement : IAuthorizationRequirement
    {
        public Guid AdId { get; }

        public AdOwnershipRequirement(Guid adId)
        {
            AdId = adId;
        }
    }
}