using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Common.Interfaces;

namespace Makitii.Application.Common.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor, IUserRepository userRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
        }

        public string? UserId => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) 
                                ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub");

        public string? UserName => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name) 
                                  ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("preferred_username");

        public string? Email => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email) 
                               ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("email");

        public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

        public bool IsInRole(string role)
        {
            return _httpContextAccessor.HttpContext?.User?.IsInRole(role) == true ||
                   GetRoles().Contains(role, StringComparer.OrdinalIgnoreCase);
        }

        public IEnumerable<string> GetRoles()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null) return Enumerable.Empty<string>();

            var roleClaims = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            var realmRoles = user.FindFirstValue("realm_access")?.Split(',') ?? Array.Empty<string>();
            roleClaims.AddRange(realmRoles);

            var resourceRoles = user.Claims
                .Where(c => c.Type.StartsWith("resource_access"))
                .SelectMany(c => c.Value.Split(','));
            roleClaims.AddRange(resourceRoles);

            return roleClaims.Distinct();
        }

        public string? GetClaimValue(string claimType)
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirstValue(claimType);
        }

        public async Task<Guid?> GetApplicationUserIdAsync()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || !IsAuthenticated) return null;

            // Phase 2: Try JWT claim first (optimal performance)
            var appUserId = user.GetApplicationUserId();
            if (appUserId.HasValue) return appUserId;

            // Phase 3: Fallback to database lookup for backward compatibility
            var keycloakId = user.GetUserId();
            if (string.IsNullOrEmpty(keycloakId)) return null;

            var appUser = await _userRepository.GetByKeycloakIdAsync(keycloakId);
            return appUser?.Id;
        }
    }
}