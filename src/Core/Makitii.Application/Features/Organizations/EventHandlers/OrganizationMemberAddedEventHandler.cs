using Makitii.Application.Common.Events;
using Makitii.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Organizations.EventHandlers
{
    public class OrganizationMemberAddedEventHandler : IDomainEventHandler<OrganizationMemberAddedEvent>
    {
        private readonly ILogger<OrganizationMemberAddedEventHandler> _logger;

        public OrganizationMemberAddedEventHandler(ILogger<OrganizationMemberAddedEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task Handle(OrganizationMemberAddedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Organization member added: User {UserId} added to organization {OrganizationId} with role {Role} by {AddedBy}",
                    domainEvent.UserId, 
                    domainEvent.OrganizationId, 
                    domainEvent.Role,
                    domainEvent.AddedBy);

                // TODO: Add any additional processing needed when organization member is added
                // Examples:
                // - Send invitation/welcome email to new member
                // - Send notification to organization admins about new member
                // - Update organization member statistics
                // - Grant appropriate permissions based on role
                // - Create audit log entry
                // - Initialize member-specific settings

                await Task.CompletedTask; // Placeholder for async operations
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling OrganizationMemberAddedEvent for organization {OrganizationId}, user {UserId}", 
                    domainEvent.OrganizationId, domainEvent.UserId);
                // Handle gracefully to not block the main operation
            }
        }
    }
}