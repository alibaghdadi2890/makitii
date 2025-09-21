namespace Makitii.Domain.Common
{
    public class NotFoundResult<T> : Result<T>
    {
        protected NotFoundResult(string entityName, object key) 
            : base($"{entityName} with key '{key}' was not found.")
        {
        }

        public static NotFoundResult<T> For(string entityName, object key) 
            => new(entityName, key);
    }

    public class NotFoundResult : Result
    {
        protected NotFoundResult(string entityName, object key) 
            : base(false, $"{entityName} with key '{key}' was not found.")
        {
        }

        public static NotFoundResult For(string entityName, object key) 
            => new(entityName, key);
    }
}