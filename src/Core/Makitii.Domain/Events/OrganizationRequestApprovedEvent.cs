using Makitii.Domain.Common;

namespace Makitii.Domain.Events
{
    public class OrganizationRequestApprovedEvent : IDomainEvent
    {
        public Guid RequestId { get; }
        public Guid UserId { get; }
        public Guid OrganizationId { get; }
        public string OrganizationName { get; }
        public string ApprovedBy { get; }
        public DateTime OccurredOn { get; }

        public OrganizationRequestApprovedEvent(Guid requestId, Guid userId, Guid organizationId, string organizationName, string approvedBy)
        {
            RequestId = requestId;
            UserId = userId;
            OrganizationId = organizationId;
            OrganizationName = organizationName;
            ApprovedBy = approvedBy;
            OccurredOn = DateTime.UtcNow;
        }
    }
}