using Microsoft.AspNetCore.Builder;
using Makitii.Infrastructure.Middleware;

namespace Makitii.Infrastructure.Extensions
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseUserValidation(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserValidationMiddleware>();
        }
    }
}