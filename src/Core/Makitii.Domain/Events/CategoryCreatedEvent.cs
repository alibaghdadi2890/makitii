using Makitii.Domain.Common;
using Makitii.Domain.Entities;

namespace Makitii.Domain.Events
{
    public class CategoryCreatedEvent : DomainEvent
    {
        public Category Category { get; }

        public CategoryCreatedEvent(Category category)
        {
            Category = category;
        }
    }
}