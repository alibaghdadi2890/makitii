namespace Makitii.Domain.Common
{
    public class EntityNotFoundException : Exception
    {
        public EntityNotFoundException(string entityName, object key)
            : base($"Entity '{entityName}' with key '{key}' was not found.")
        {
            EntityName = entityName;
            Key = key;
        }

        public EntityNotFoundException(string entityName, object key, Exception innerException)
            : base($"Entity '{entityName}' with key '{key}' was not found.", innerException)
        {
            EntityName = entityName;
            Key = key;
        }

        public string EntityName { get; }
        public object Key { get; }
    }
}