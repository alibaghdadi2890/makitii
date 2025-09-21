namespace Makitii.Domain.Common
{
    public class Result
    {
        protected Result(bool isSuccess, string? error = null)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string? Error { get; }

        public static Result Success() => new(true);
        public static Result Failure(string error) => new(false, error);

        public static Result<T> Success<T>(T value) => Result<T>.Success(value);
        public static Result<T> Failure<T>(string error) => Result<T>.Failure(error);
    }

    public class Result<T> : Result
    {
        private readonly T? _value;

        protected Result(T value) : base(true)
        {
            _value = value;
        }

        protected Result(string error) : base(false, error)
        {
            _value = default;
        }

        public T Value => IsSuccess 
            ? _value! 
            : throw new InvalidOperationException("Cannot access value of a failed result.");

        public static Result<T> Success(T value) => new(value);
        public static Result<T> Failure(string error) => new(error);

        public static implicit operator Result<T>(T value) => Success(value);

        public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<string, TResult> onFailure)
        {
            return IsSuccess ? onSuccess(Value) : onFailure(Error!);
        }

        public async Task<TResult> MatchAsync<TResult>(
            Func<T, Task<TResult>> onSuccess, 
            Func<string, Task<TResult>> onFailure)
        {
            return IsSuccess ? await onSuccess(Value) : await onFailure(Error!);
        }
    }
}