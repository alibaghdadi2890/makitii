using Makitii.Application.Common.Events;
using Makitii.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Categories.EventHandlers
{
    public class CategoryCreatedEventHandler : IDomainEventHandler<CategoryCreatedEvent>
    {
        private readonly ILogger<CategoryCreatedEventHandler> _logger;

        public CategoryCreatedEventHandler(ILogger<CategoryCreatedEventHandler> logger)
        {
            _logger = logger;
        }

        public Task Handle(CategoryCreatedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Category created: {CategoryName} (ID: {CategoryId})", 
                domainEvent.Category.Name, 
                domainEvent.Category.Id);

            // Here you could add additional logic like:
            // - Send notifications
            // - Update search indexes
            // - Invalidate caches
            // - Publish integration events
            // - Generate audit logs

            return Task.CompletedTask;
        }
    }
}