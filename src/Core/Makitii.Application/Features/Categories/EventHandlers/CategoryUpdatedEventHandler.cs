using Makitii.Application.Common.Events;
using Makitii.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Categories.EventHandlers
{
    public class CategoryUpdatedEventHandler : IDomainEventHandler<CategoryUpdatedEvent>
    {
        private readonly ILogger<CategoryUpdatedEventHandler> _logger;

        public CategoryUpdatedEventHandler(ILogger<CategoryUpdatedEventHandler> logger)
        {
            _logger = logger;
        }

        public Task Handle(CategoryUpdatedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Category updated: {CategoryName} (ID: {CategoryId})", 
                domainEvent.Category.Name, 
                domainEvent.Category.Id);

            // Here you could add additional logic like:
            // - Update search indexes
            // - Invalidate caches
            // - Publish integration events
            // - Generate audit logs
            // - Update dependent data

            return Task.CompletedTask;
        }
    }
}