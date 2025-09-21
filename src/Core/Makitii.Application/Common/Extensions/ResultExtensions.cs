using Makitii.Domain.Common;
using Microsoft.AspNetCore.Http;

namespace Makitii.Application.Common.Extensions
{
    public static class ResultExtensions
    {
        public static IResult ToHttpResult<T>(this Result<T> result)
        {
            return result.Match<IResult>(
                onSuccess: value => Results.Ok(value),
                onFailure: error => result switch
                {
                    NotFoundResult<T> => Results.NotFound(error),
                    ConflictResult<T> => Results.Conflict(error),
                    ValidationResult<T> validationResult => Results.BadRequest(new
                    {
                        Message = error,
                        Errors = validationResult.Errors.Select(e => new { e.Field, e.Message })
                    }),
                    _ => Results.Problem(detail: error, statusCode: 500, title: "Internal Server Error")
                });
        }

        public static IResult ToHttpResult(this Result result)
        {
            if (result.IsSuccess)
                return Results.NoContent();

            return result switch
            {
                NotFoundResult => Results.NotFound(result.Error),
                ConflictResult => Results.Conflict(result.Error),
                ValidationResult validationResult => Results.BadRequest(new
                {
                    Message = result.Error,
                    Errors = validationResult.Errors.Select(e => new { e.Field, e.Message })
                }),
                _ => Results.Problem(detail: result.Error, statusCode: 500, title: "Internal Server Error")
            };
        }
    }
}