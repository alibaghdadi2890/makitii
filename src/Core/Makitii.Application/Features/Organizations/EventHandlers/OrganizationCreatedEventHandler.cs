using Makitii.Application.Common.Events;
using Makitii.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Organizations.EventHandlers
{
    public class OrganizationCreatedEventHandler : IDomainEventHandler<OrganizationCreatedEvent>
    {
        private readonly ILogger<OrganizationCreatedEventHandler> _logger;

        public OrganizationCreatedEventHandler(ILogger<OrganizationCreatedEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task Handle(OrganizationCreatedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Organization created: {OrganizationId} - {OrganizationName} by {CreatedBy}",
                    domainEvent.OrganizationId, 
                    domainEvent.OrganizationName, 
                    domainEvent.CreatedBy);

                // TODO: Add any additional processing needed when organization is created
                // Examples:
                // - Send notification to admin users
                // - Create default organization settings
                // - Initialize organization analytics
                // - Send welcome email to organization owner

                await Task.CompletedTask; // Placeholder for async operations
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling OrganizationCreatedEvent for organization {OrganizationId}", 
                    domainEvent.OrganizationId);
                // Consider whether to rethrow or handle gracefully
                // For now, we'll handle gracefully to not block the main operation
            }
        }
    }
}