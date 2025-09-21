using Makitii.Application.Common.Events;
using Makitii.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Organizations.EventHandlers
{
    public class OrganizationRequestApprovedEventHandler : IDomainEventHandler<OrganizationRequestApprovedEvent>
    {
        private readonly ILogger<OrganizationRequestApprovedEventHandler> _logger;

        public OrganizationRequestApprovedEventHandler(ILogger<OrganizationRequestApprovedEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task Handle(OrganizationRequestApprovedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Organization request approved: {RequestId} - Created organization {OrganizationId} ({OrganizationName}) for user {UserId} by {ApprovedBy}",
                    domainEvent.RequestId, 
                    domainEvent.OrganizationId,
                    domainEvent.OrganizationName, 
                    domainEvent.UserId,
                    domainEvent.ApprovedBy);

                // TODO: Add any additional processing needed when organization request is approved
                // Examples:
                // - Send approval notification email to requesting user
                // - Send welcome email with organization setup instructions
                // - Create default organization settings and preferences
                // - Initialize organization dashboard
                // - Update user permissions and roles
                // - Create audit log entry

                await Task.CompletedTask; // Placeholder for async operations
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling OrganizationRequestApprovedEvent for request {RequestId}", 
                    domainEvent.RequestId);
                // Handle gracefully to not block the main operation
            }
        }
    }
}