using Makitii.Application.Common.Interfaces;
using Makitii.Infrastructure.Data;
using Makitii.Infrastructure.Data.Interceptors;
using Makitii.Infrastructure.Data.Repositories;
using Makitii.Infrastructure.Services;
using Makitii.Infrastructure.Extensions;
using Makitii.Application.Common.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Makitii.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Database connection string 'DefaultConnection' not found.");

            // Register the domain event interceptor as singleton
            services.AddSingleton<DomainEventInterceptor>();

            // Add Entity Framework with connection pooling
            services.AddDbContextPool<ApplicationDbContext>((serviceProvider, options) =>
            {
                var interceptor = serviceProvider.GetRequiredService<DomainEventInterceptor>();
                
                options.UseNpgsql(connectionString, npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null);
                });
                
                // Add the domain event interceptor
                options.AddInterceptors(interceptor);
                
                // Configure for production performance
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                options.EnableSensitiveDataLogging(false);
                options.EnableServiceProviderCaching(true);
                options.EnableDetailedErrors(false);
            }, poolSize: 128); // Configure connection pool size

            // Register repositories
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICategoryPropertyRepository, CategoryPropertyRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAdRepository, AdRepository>();
            
            // Register organization repositories
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<IOrganizationRequestRepository, OrganizationRequestRepository>();
            
            // Register anonymous tracking repositories
            services.AddScoped<IAnonymousSessionRepository, AnonymousSessionRepository>();
            services.AddScoped<IAnonymousActivityRepository, AnonymousActivityRepository>();
            services.AddScoped<IAnonymousInterestRepository, AnonymousInterestRepository>();
            
            // Register phone verification repository
            services.AddScoped<IPhoneVerificationRepository, PhoneVerificationRepository>();
            
            // Register SMS service (mock for development)
            services.AddScoped<ISmsService, MockSmsService>();

            // Configure Keycloak Admin settings
            services.Configure<KeycloakAdminSettings>(configuration.GetSection(KeycloakAdminSettings.SectionName));

            // Configure Image Upload settings
            services.Configure<ImageUploadSettings>(configuration.GetSection("ImageUpload"));

            // Register Keycloak Admin service with HttpClient
            services.AddHttpClient<IKeycloakAdminService, KeycloakAdminService>();

            // Register Image Upload service
            services.AddScoped<IImageUploadService, LocalImageUploadService>();

            // Register Transaction service
            services.AddScoped<ITransactionService, TransactionService>();

            // Configure JSON serialization with UTC DateTime handling
            services.ConfigureJsonWithUtcDateTimes();

            return services;
        }
    }
}