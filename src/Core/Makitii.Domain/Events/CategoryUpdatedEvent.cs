using Makitii.Domain.Common;
using Makitii.Domain.Entities;

namespace Makitii.Domain.Events
{
    public class CategoryUpdatedEvent : DomainEvent
    {
        public Category Category { get; }

        public CategoryUpdatedEvent(Category category)
        {
            Category = category;
        }
    }
}