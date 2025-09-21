namespace Makitii.Domain.Common
{
    public class ValidationResult : Result
    {
        public IReadOnlyList<ValidationError> Errors { get; }

        protected ValidationResult(IEnumerable<ValidationError> errors) 
            : base(false, "Validation failed")
        {
            Errors = errors.ToList().AsReadOnly();
        }

        public static ValidationResult WithErrors(IEnumerable<ValidationError> errors) 
            => new(errors);

        public static ValidationResult WithErrors(params ValidationError[] errors) 
            => new(errors);

        public static ValidationResult WithError(string field, string message)
            => new(new[] { new ValidationError(field, message) });
    }

    public class ValidationResult<T> : Result<T>
    {
        public IReadOnlyList<ValidationError> Errors { get; }

        protected ValidationResult(IEnumerable<ValidationError> errors) 
            : base("Validation failed")
        {
            Errors = errors.ToList().AsReadOnly();
        }

        public static ValidationResult<T> WithErrors(IEnumerable<ValidationError> errors) 
            => new(errors);

        public static ValidationResult<T> WithErrors(params ValidationError[] errors) 
            => new(errors);

        public static ValidationResult<T> WithError(string field, string message)
            => new(new[] { new ValidationError(field, message) });
    }

    public record ValidationError(string Field, string Message);
}