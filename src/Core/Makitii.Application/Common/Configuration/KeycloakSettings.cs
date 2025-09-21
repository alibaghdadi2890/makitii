namespace Makitii.Application.Common.Configuration
{
    public class KeycloakSettings
    {
        public const string SectionName = "Keycloak";

        public string Authority { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string MetadataAddress { get; set; } = string.Empty;
        public bool RequireHttpsMetadata { get; set; } = true;
        public bool ValidateIssuer { get; set; } = true;
        public bool ValidateAudience { get; set; } = true;
        public bool ValidateLifetime { get; set; } = true;
        public bool ValidateIssuerSigningKey { get; set; } = true;
        public int ClockSkew { get; set; } = 5;
        public string NameClaimType { get; set; } = "name";
        public string RoleClaimType { get; set; } = "realm_access.roles";
        public AdminSettings Admin { get; set; } = new();
        public UserSettings User { get; set; } = new();
    }

    public class AdminSettings
    {
        public string Realm { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public string[] RequiredRoles { get; set; } = Array.Empty<string>();
    }

    public class UserSettings
    {
        public string Realm { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string[] RequiredRoles { get; set; } = Array.Empty<string>();
    }
}