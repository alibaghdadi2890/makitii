using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Makitii.Application.Common.Configuration;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Common.Services;
using System.Security.Claims;

namespace Makitii.Application.Common.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddKeycloakAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var keycloakSettings = new KeycloakSettings();
            configuration.GetSection(KeycloakSettings.SectionName).Bind(keycloakSettings);
            services.Configure<KeycloakSettings>(configuration.GetSection(KeycloakSettings.SectionName));

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.Authority = keycloakSettings.Authority;
                options.RequireHttpsMetadata = keycloakSettings.RequireHttpsMetadata;

                // Let the middleware automatically configure from metadata
                options.MetadataAddress = keycloakSettings.MetadataAddress;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = keycloakSettings.ValidateIssuer,
                    ValidIssuer = keycloakSettings.ValidateIssuer ? keycloakSettings.Authority : null,
                    ValidateAudience = keycloakSettings.ValidateAudience,
                    ValidAudience = keycloakSettings.ValidateAudience ? keycloakSettings.Audience : null,
                    ValidateLifetime = keycloakSettings.ValidateLifetime,
                    ValidateIssuerSigningKey = keycloakSettings.ValidateIssuerSigningKey,
                    ClockSkew = TimeSpan.FromMinutes(keycloakSettings.ClockSkew),
                    NameClaimType = keycloakSettings.NameClaimType,
                    RoleClaimType = keycloakSettings.RoleClaimType
                    // Remove IssuerSigningKeyResolver - let it be auto-resolved from metadata
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var claimsIdentity = context.Principal?.Identity as ClaimsIdentity;
                        if (claimsIdentity != null)
                        {
                            MapKeycloakClaims(claimsIdentity);
                        }
                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = delegate (AuthenticationFailedContext context)
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers["Token-Expired"] = "true";
                        }
                        if (context.Exception.GetType() == typeof(SecurityTokenValidationException))
                        {
                            context.Response.Headers["Token-Validation"] = "true";
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            return services;
        }

        private static void MapKeycloakClaims(ClaimsIdentity identity)
        {
            var subClaim = identity.FindFirst("sub");
            if (subClaim != null && !identity.HasClaim(ClaimTypes.NameIdentifier, subClaim.Value))
            {
                identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, subClaim.Value));
            }

            var emailClaim = identity.FindFirst("email");
            if (emailClaim != null && !identity.HasClaim(ClaimTypes.Email, emailClaim.Value))
            {
                identity.AddClaim(new Claim(ClaimTypes.Email, emailClaim.Value));
            }

            var nameClaim = identity.FindFirst("name");
            if (nameClaim != null && !identity.HasClaim(ClaimTypes.Name, nameClaim.Value))
            {
                identity.AddClaim(new Claim(ClaimTypes.Name, nameClaim.Value));
            }

            var preferredUsernameClaim = identity.FindFirst("preferred_username");
            if (preferredUsernameClaim != null && !identity.HasClaim(ClaimTypes.Name, preferredUsernameClaim.Value))
            {
                identity.AddClaim(new Claim(ClaimTypes.Name, preferredUsernameClaim.Value));
            }

            var realmRolesClaim = identity.FindFirst("realm_access");
            if (realmRolesClaim != null)
            {
                var roles = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(realmRolesClaim.Value);
                if (roles != null && roles.TryGetValue("roles", out var rolesObj))
                {
                    var rolesList = System.Text.Json.JsonSerializer.Deserialize<string[]>(rolesObj.ToString()!);
                    if (rolesList != null)
                    {
                        foreach (var role in rolesList)
                        {
                            identity.AddClaim(new Claim(ClaimTypes.Role, role));
                        }
                    }
                }
            }
        }

        public static string? GetUserId(this ClaimsPrincipal principal)
        {
            return principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public static Guid? GetApplicationUserId(this ClaimsPrincipal principal)
        {
            var claim = principal?.FindFirst("app_user_id")?.Value;
            return Guid.TryParse(claim, out var id) ? id : null;
        }

        public static string? GetUserEmail(this ClaimsPrincipal principal)
        {
            return principal?.FindFirst(ClaimTypes.Email)?.Value;
        }

        public static string? GetUserName(this ClaimsPrincipal principal)
        {
            return principal?.FindFirst(ClaimTypes.Name)?.Value;
        }

        public static IEnumerable<string> GetUserRoles(this ClaimsPrincipal principal)
        {
            return principal?.FindAll(ClaimTypes.Role)?.Select(c => c.Value) ?? Enumerable.Empty<string>();
        }
    }
}