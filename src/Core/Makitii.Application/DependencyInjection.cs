using FluentValidation;
using Makitii.Application.Common.Events;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Common.Services;
using Makitii.Application.Features.Categories.Services;
using Makitii.Application.Features.Users.Services;
using Makitii.Application.Features.Ads.Services;
using Makitii.Application.Features.AnonymousTracking.Services;
using Makitii.Application.Features.Recommendations.Services;
using Makitii.Application.Features.Organizations.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Makitii.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserRegistrationService, UserRegistrationService>();
            services.AddScoped<IAdService, AdService>();
            services.AddScoped<IValidationService, ValidationService>();
            
            // Register admin services
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IAdminUserService, AdminUserService>();
            
            // Register anonymous tracking services
            services.AddScoped<IAnonymousSessionService, AnonymousSessionService>();
            services.AddScoped<IAnonymousActivityService, AnonymousActivityService>();
            services.AddScoped<IAnonymousInterestService, AnonymousInterestService>();
            services.AddScoped<IAnonymousTrackingBackgroundService, AnonymousTrackingBackgroundService>();
            
            // Register recommendation services
            services.AddScoped<ICollaborativeFilteringService, CollaborativeFilteringService>();
            services.AddScoped<IContentBasedFilteringService, ContentBasedFilteringService>();
            services.AddScoped<ILocationBasedFilteringService, LocationBasedFilteringService>();
            services.AddScoped<IRecommendationScoringService, RecommendationScoringService>();
            services.AddScoped<IRecommendationCacheService, RecommendationCacheService>();
            services.AddScoped<IRecommendationABTestingService, RecommendationABTestingService>();
            services.AddScoped<IRecommendationService, RecommendationService>();
            
            // Register phone verification services
            services.AddScoped<IPhoneVerificationService, PhoneVerificationService>();
            
            // Register organization services
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<IOrganizationRequestService, OrganizationRequestService>();
            
            // Register domain event infrastructure
            services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
            
            // Register FluentValidation validators
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            
            // Register domain event handlers
            RegisterDomainEventHandlers(services);
            
            return services;
        }

        private static void RegisterDomainEventHandlers(IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var handlerTypes = assembly.GetTypes()
                .Where(t => t.GetInterfaces()
                    .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>)))
                .ToList();

            foreach (var handlerType in handlerTypes)
            {
                var interfaceTypes = handlerType.GetInterfaces()
                    .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>));

                foreach (var interfaceType in interfaceTypes)
                {
                    services.AddScoped(interfaceType, handlerType);
                }
            }
        }
    }
}