using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Authorization.Requirements;
using Makitii.Application.Common.Authorization.Handlers;

namespace Makitii.Application.Common.Extensions
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddKeycloakAuthorization(this IServiceCollection services)
        {
            services.AddScoped<IAuthorizationHandler, RoleRequirementHandler>();
            services.AddScoped<IAuthorizationHandler, OrganizationMembershipHandler>();
            services.AddScoped<IAuthorizationHandler, OrganizationAdminHandler>();

            services.AddAuthorization(options =>
            {
                options.AddPolicy(Policies.Admin, policy =>
                {
                    policy.Requirements.Add(new RoleRequirement(Roles.Admin, Roles.SuperAdmin));
                });

                options.AddPolicy(Policies.SuperAdmin, policy =>
                {
                    policy.Requirements.Add(new RoleRequirement(Roles.SuperAdmin));
                });

                options.AddPolicy(Policies.User, policy =>
                {
                    policy.Requirements.Add(new RoleRequirement(Roles.User, Roles.Admin, Roles.SuperAdmin));
                });

                options.AddPolicy(Policies.AdModerator, policy =>
                {
                    policy.Requirements.Add(new RoleRequirement(Roles.Moderator, Roles.Admin, Roles.SuperAdmin));
                });

                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });

            return services;
        }
    }
}