using Makitii.Domain.Common;

namespace Makitii.Domain.Events
{
    public class CategoryDeletedEvent : DomainEvent
    {
        public Guid CategoryId { get; }
        public string CategoryName { get; }

        public CategoryDeletedEvent(Guid categoryId, string categoryName)
        {
            CategoryId = categoryId;
            CategoryName = categoryName;
        }
    }
}