namespace Makitii.Domain.Common
{
    public class ConflictResult<T> : Result<T>
    {
        protected ConflictResult(string message) 
            : base(message)
        {
        }

        public static ConflictResult<T> WithMessage(string message) 
            => new(message);

        public static ConflictResult<T> AlreadyExists(string entityName, string identifier)
            => new($"{entityName} with identifier '{identifier}' already exists.");
    }

    public class ConflictResult : Result
    {
        protected ConflictResult(string message) 
            : base(false, message)
        {
        }

        public static ConflictResult WithMessage(string message) 
            => new(message);

        public static ConflictResult AlreadyExists(string entityName, string identifier)
            => new($"{entityName} with identifier '{identifier}' already exists.");
    }
}