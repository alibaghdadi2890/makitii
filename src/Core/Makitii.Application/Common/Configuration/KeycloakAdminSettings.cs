namespace Makitii.Application.Common.Configuration
{
    public class KeycloakAdminSettings
    {
        public const string SectionName = "KeycloakAdmin";

        public string Url { get; set; } = string.Empty;
        public string Realm { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string AuthRealm { get; set; } = "master";
    }
}