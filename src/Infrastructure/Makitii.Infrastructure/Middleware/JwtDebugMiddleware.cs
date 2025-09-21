using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Makitii.Infrastructure.Middleware
{
    public class JwtDebugMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<JwtDebugMiddleware> _logger;

        public JwtDebugMiddleware(RequestDelegate next, ILogger<JwtDebugMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader))
            {
                _logger.LogInformation("Authorization header received: {Header}", authHeader);

                if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    var token = authHeader.Substring("Bearer ".Length).Trim();
                    if (!string.IsNullOrEmpty(token))
                    {
                        // Log structure info
                        var parts = token.Split('.');
                        _logger.LogInformation("JWT parts count: {Count}", parts.Length);
                        if (parts.Length == 3)
                        {
                            _logger.LogInformation("JWT header length: {Len}", parts[0].Length);
                            _logger.LogInformation("JWT payload length: {Len}", parts[1].Length);

                            // Decode header for inspection (Base64Url decoding)
                            try
                            {
                                var headerJson = Encoding.UTF8.GetString(Base64UrlDecode(parts[0]));
                                _logger.LogInformation("JWT header JSON: {HeaderJson}", headerJson);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Failed to decode JWT header");
                            }
                        }
                        else
                        {
                            _logger.LogWarning("Token is not a valid JWT format (expected 3 parts)");
                        }
                    }
                }
            }

            await _next(context);
        }

        private static byte[] Base64UrlDecode(string input)
        {
            string output = input.Replace('-', '+').Replace('_', '/');
            switch (output.Length % 4)
            {
                case 2: output += "=="; break;
                case 3: output += "="; break;
            }
            return Convert.FromBase64String(output);
        }
    }

}
