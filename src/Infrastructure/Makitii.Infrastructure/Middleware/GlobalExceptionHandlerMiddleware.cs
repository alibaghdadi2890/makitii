using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using Makitii.Domain.Common;
using Makitii.Infrastructure.Extensions;

namespace Makitii.Infrastructure.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Generate correlation ID for tracking
            var correlationId = Guid.NewGuid().ToString();
            context.Items["CorrelationId"] = correlationId;

            // Log the exception with correlation ID
            _logger.LogError(exception,
                "An unhandled exception occurred. CorrelationId: {CorrelationId}, RequestPath: {RequestPath}, RequestMethod: {RequestMethod}",
                correlationId, context.Request.Path, context.Request.Method);

            // Determine response based on exception type
            var (statusCode, message, errors) = GetExceptionResponse(exception);

            // Create error response
            var response = new ErrorResponse
            {
                Message = message,
                StatusCode = (int)statusCode,
                CorrelationId = correlationId,
                Timestamp = DateTime.UtcNow,
                Path = context.Request.Path,
                Errors = errors
            };

            // Set response properties
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            // Write response
            var jsonResponse = JsonSerializer.Serialize(response, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());

            await context.Response.WriteAsync(jsonResponse);
        }

        private static (HttpStatusCode StatusCode, string Message, Dictionary<string, string[]>? Errors) GetExceptionResponse(Exception exception)
        {
            return exception switch
            {
                EntityNotFoundException => (
                    HttpStatusCode.NotFound,
                    exception.Message,
                    null
                ),
                ValidationException validationEx => (
                    HttpStatusCode.BadRequest,
                    "Validation failed",
                    validationEx.Errors
                ),
                BusinessRuleException => (
                    HttpStatusCode.BadRequest,
                    exception.Message,
                    null
                ),
                ConflictException => (
                    HttpStatusCode.Conflict,
                    exception.Message,
                    null
                ),
                UnauthorizedAccessException => (
                    HttpStatusCode.Unauthorized,
                    "Unauthorized access",
                    null
                ),
                InvalidOperationException => (
                    HttpStatusCode.BadRequest,
                    exception.Message,
                    null
                ),
                ArgumentException => (
                    HttpStatusCode.BadRequest,
                    exception.Message,
                    null
                ),
                _ => (
                    HttpStatusCode.InternalServerError,
                    "An internal server error occurred",
                    null
                )
            };
        }
    }

    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public string CorrelationId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Path { get; set; } = string.Empty;
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}