namespace Makitii.Application.Common.Authorization
{
    public static class Policies
    {
        public const string Admin = "AdminPolicy";
        public const string SuperAdmin = "SuperAdminPolicy";
        public const string User = "UserPolicy";
        public const string AdOwner = "AdOwnerPolicy";
        public const string AdModerator = "AdModeratorPolicy";
        public const string OrganizationMember = "OrganizationMemberPolicy";
        public const string OrganizationAdmin = "OrganizationAdminPolicy";
    }

    public static class Roles
    {
        public const string Admin = "admin";
        public const string SuperAdmin = "super-admin";
        public const string User = "user";
        public const string Moderator = "moderator";
    }
}