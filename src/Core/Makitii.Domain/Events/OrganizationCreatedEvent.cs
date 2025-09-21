using Makitii.Domain.Common;

namespace Makitii.Domain.Events
{
    public class OrganizationCreatedEvent : IDomainEvent
    {
        public Guid OrganizationId { get; }
        public string OrganizationName { get; }
        public string CreatedBy { get; }
        public DateTime OccurredOn { get; }

        public OrganizationCreatedEvent(Guid organizationId, string organizationName, string createdBy)
        {
            OrganizationId = organizationId;
            OrganizationName = organizationName;
            CreatedBy = createdBy;
            OccurredOn = DateTime.UtcNow;
        }
    }
}