using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Common.Interfaces;

namespace Makitii.Infrastructure.Middleware
{
    public class UserValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<UserValidationMiddleware> _logger;

        public UserValidationMiddleware(RequestDelegate next, ILogger<UserValidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IUserRepository userRepository)
        {
            // Skip validation for anonymous endpoints
            if (!context.User.Identity?.IsAuthenticated == true)
            {
                await _next(context);
                return;
            }

            // Skip validation for health checks and other system endpoints
            var path = context.Request.Path.Value?.ToLower();
            if (IsSystemEndpoint(path))
            {
                await _next(context);
                return;
            }

            try
            {
                // Get application user ID from JWT or fallback to database lookup
                var appUserId = context.User.GetApplicationUserId();
                
                if (appUserId.HasValue)
                {
                    // Validate user from JWT claim
                    var isValid = await ValidateUserAsync(userRepository, appUserId.Value);
                    if (!isValid)
                    {
                        _logger.LogWarning("Invalid application user ID {AppUserId} in JWT token", appUserId);
                        context.Response.StatusCode = 401;
                        await context.Response.WriteAsync("User account is no longer valid");
                        return;
                    }
                }
                else
                {
                    // Fallback: validate via Keycloak ID
                    var keycloakId = context.User.GetUserId();
                    if (!string.IsNullOrEmpty(keycloakId))
                    {
                        var user = await userRepository.GetByKeycloakIdAsync(keycloakId);
                        if (user == null || !user.IsActive || user.IsDeleted)
                        {
                            _logger.LogWarning("User with Keycloak ID {KeycloakId} not found or inactive", keycloakId);
                            context.Response.StatusCode = 401;
                            await context.Response.WriteAsync("User account is no longer valid");
                            return;
                        }
                    }
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating user in middleware");
                // Continue request on validation error to avoid breaking the application
                await _next(context);
            }
        }

        private async Task<bool> ValidateUserAsync(IUserRepository userRepository, Guid applicationUserId)
        {
            try
            {
                var user = await userRepository.GetByIdAsync(applicationUserId);
                return user != null && user.IsActive && !user.IsDeleted;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating user {ApplicationUserId}", applicationUserId);
                return false;
            }
        }

        private static bool IsSystemEndpoint(string? path)
        {
            if (string.IsNullOrEmpty(path)) return false;

            var systemPaths = new[]
            {
                "/health",
                "/admin/health",
                "/api/health",
                "/swagger",
                "/openapi",
                "/.well-known"
            };

            return systemPaths.Any(systemPath => path.StartsWith(systemPath, StringComparison.OrdinalIgnoreCase));
        }
    }
}