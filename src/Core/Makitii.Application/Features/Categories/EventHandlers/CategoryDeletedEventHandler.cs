using Makitii.Application.Common.Events;
using Makitii.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Categories.EventHandlers
{
    public class CategoryDeletedEventHandler : IDomainEventHandler<CategoryDeletedEvent>
    {
        private readonly ILogger<CategoryDeletedEventHandler> _logger;

        public CategoryDeletedEventHandler(ILogger<CategoryDeletedEventHandler> logger)
        {
            _logger = logger;
        }

        public Task Handle(CategoryDeletedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Category deleted: {CategoryName} (ID: {CategoryId})", 
                domainEvent.CategoryName, 
                domainEvent.CategoryId);

            // Here you could add additional logic like:
            // - Clean up related data
            // - Update search indexes
            // - Invalidate caches
            // - Publish integration events
            // - Generate audit logs
            // - Handle cascading deletes

            return Task.CompletedTask;
        }
    }
}