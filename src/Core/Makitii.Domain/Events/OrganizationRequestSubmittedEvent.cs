using Makitii.Domain.Common;

namespace Makitii.Domain.Events
{
    public class OrganizationRequestSubmittedEvent : IDomainEvent
    {
        public Guid RequestId { get; }
        public Guid UserId { get; }
        public string OrganizationName { get; }
        public DateTime OccurredOn { get; }

        public OrganizationRequestSubmittedEvent(Guid requestId, Guid userId, string organizationName)
        {
            RequestId = requestId;
            UserId = userId;
            OrganizationName = organizationName;
            OccurredOn = DateTime.UtcNow;
        }
    }
}