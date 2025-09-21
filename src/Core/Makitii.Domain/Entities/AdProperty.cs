using Makitii.Domain.Common;

namespace Makitii.Domain.Entities
{
    public class AdProperty : BaseEntity
    {
        public Guid AdId { get; set; }
        public Guid CategoryPropertyId { get; set; }
        public string Value { get; set; } = string.Empty;

        public virtual Ad Ad { get; set; } = null!;
        public virtual CategoryProperty CategoryProperty { get; set; } = null!;

        public T? GetValue<T>()
        {
            if (string.IsNullOrEmpty(Value))
                return default(T);

            try
            {
                return (T)Convert.ChangeType(Value, typeof(T));
            }
            catch
            {
                return default(T);
            }
        }

        public bool HasValue => !string.IsNullOrWhiteSpace(Value);
    }
}