namespace Makitii.Application.Common.Configuration
{
    public class CorsSettings
    {
        public const string SectionName = "Cors";
        
        public string PolicyName { get; set; } = "AllowFrontend";
        public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
        public bool AllowCredentials { get; set; } = true;
        public string[] AllowedMethods { get; set; } = { "GET", "POST", "PUT", "DELETE", "OPTIONS", "PATCH" };
        public string[] AllowedHeaders { get; set; } = { "*" };
    }
}