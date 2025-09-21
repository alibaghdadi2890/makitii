using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Domain.Events
{
    public class OrganizationMemberAddedEvent : IDomainEvent
    {
        public Guid OrganizationId { get; }
        public Guid UserId { get; }
        public OrganizationMemberRole Role { get; }
        public string AddedBy { get; }
        public DateTime OccurredOn { get; }

        public OrganizationMemberAddedEvent(Guid organizationId, Guid userId, OrganizationMemberRole role, string addedBy)
        {
            OrganizationId = organizationId;
            UserId = userId;
            Role = role;
            AddedBy = addedBy;
            OccurredOn = DateTime.UtcNow;
        }
    }
}