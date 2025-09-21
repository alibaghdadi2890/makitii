using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Makitii.Application.Common.Events;
using Makitii.Domain.Common;

namespace Makitii.Infrastructure.Data.Interceptors
{
    public class DomainEventInterceptor : SaveChangesInterceptor
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public DomainEventInterceptor(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        public override async ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData,
            int result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is not null)
            {
                await DispatchDomainEventsAsync(eventData.Context, cancellationToken);
            }

            return await base.SavedChangesAsync(eventData, result, cancellationToken);
        }

        public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
        {
            if (eventData.Context is not null)
            {
                DispatchDomainEventsAsync(eventData.Context).GetAwaiter().GetResult();
            }

            return base.SavedChanges(eventData, result);
        }

        private async Task DispatchDomainEventsAsync(DbContext context, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var domainEventDispatcher = scope.ServiceProvider.GetService<IDomainEventDispatcher>();
            if (domainEventDispatcher == null) return;

            var entitiesWithEvents = context.ChangeTracker.Entries<BaseEntity>()
                .Where(e => e.Entity.DomainEvents.Any())
                .Select(e => e.Entity)
                .ToList();

            var domainEvents = entitiesWithEvents
                .SelectMany(e => e.DomainEvents)
                .ToList();

            // Clear domain events from entities
            entitiesWithEvents.ForEach(e => e.ClearDomainEvents());

            // Dispatch all domain events
            if (domainEvents.Any())
            {
                await domainEventDispatcher.DispatchAsync(domainEvents, cancellationToken);
            }
        }
    }
}