namespace Makitii.Application.Common.Interfaces
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
        string? UserName { get; }
        string? Email { get; }
        bool IsAuthenticated { get; }
        bool IsInRole(string role);
        IEnumerable<string> GetRoles();
        string? GetClaimValue(string claimType);
        Task<Guid?> GetApplicationUserIdAsync();
    }
}