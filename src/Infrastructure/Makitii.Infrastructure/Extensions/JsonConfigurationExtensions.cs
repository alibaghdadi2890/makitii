using System.Text.Json;
using System.Text.Json.Serialization;
using Makitii.Infrastructure.Serialization;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;

namespace Makitii.Infrastructure.Extensions
{
    /// <summary>
    /// Extension methods for configuring JSON serialization with UTC DateTime handling.
    /// </summary>
    public static class JsonConfigurationExtensions
    {
        /// <summary>
        /// Configures JSON options with UTC DateTime converters and consistent settings.
        /// </summary>
        public static JsonSerializerOptions ConfigureForUtcDateTimes(this JsonSerializerOptions options)
        {
            // Add UTC DateTime converters
            options.Converters.Add(new UtcDateTimeConverter());
            options.Converters.Add(new UtcNullableDateTimeConverter());
            
            // Configure general JSON settings
            options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.WriteIndented = false;
            options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            
            // Handle enum serialization as strings
            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
            
            return options;
        }

        /// <summary>
        /// Configures ASP.NET Core JSON options for HTTP requests/responses.
        /// </summary>
        public static IServiceCollection ConfigureJsonWithUtcDateTimes(this IServiceCollection services)
        {
            services.Configure<JsonOptions>(options =>
            {
                options.SerializerOptions.ConfigureForUtcDateTimes();
            });

            return services;
        }

        /// <summary>
        /// Gets pre-configured JsonSerializerOptions for manual serialization operations.
        /// Use this for consistent JSON handling throughout the application.
        /// </summary>
        public static JsonSerializerOptions GetUtcDateTimeJsonOptions()
        {
            return new JsonSerializerOptions().ConfigureForUtcDateTimes();
        }
    }
}