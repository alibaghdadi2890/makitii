using FluentValidation;
using Makitii.Domain.Common;

namespace Makitii.Application.Common.Services
{
    public interface IValidationService
    {
        Task<Result> ValidateAsync<T>(T model, IValidator<T> validator);
        Task<Result<TResult>> ValidateAsync<T, TResult>(T model, IValidator<T> validator, Func<Result<TResult>> onSuccess);
    }

    public class ValidationService : IValidationService
    {
        public async Task<Result> ValidateAsync<T>(T model, IValidator<T> validator)
        {
            var validationResult = await validator.ValidateAsync(model);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => 
                    new ValidationError(e.PropertyName, e.ErrorMessage));
                
                return ValidationResult.WithErrors(errors);
            }

            return Result.Success();
        }

        public async Task<Result<TResult>> ValidateAsync<T, TResult>(T model, IValidator<T> validator, Func<Result<TResult>> onSuccess)
        {
            var validationResult = await validator.ValidateAsync(model);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => 
                    new ValidationError(e.PropertyName, e.ErrorMessage));
                
                return ValidationResult<TResult>.WithErrors(errors);
            }

            return onSuccess();
        }
    }
}