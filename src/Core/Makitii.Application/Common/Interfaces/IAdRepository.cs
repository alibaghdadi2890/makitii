using Makitii.Application.Common.DTOs;
using Makitii.Application.Features.Ads.DTOs;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Application.Common.Interfaces
{
    public interface IAdRepository
    {
        Task<Ad?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Ad?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Ad?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
        Task<Ad> CreateAsync(Ad ad, CancellationToken cancellationToken = default);
        Task<Ad> UpdateAsync(Ad ad, CancellationToken cancellationToken = default);
        Task UpdateAdViewsCountAsync(Guid adId, int count, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Ad>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Ad>> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Ad> Ads, int TotalCount)> GetByOrganizationIdAsync(Guid organizationId, int page = 1, int limit = 12, CancellationToken cancellationToken = default);
        Task<IEnumerable<Ad>> GetActiveAdsAsync(int skip = 0, int take = 50, CancellationToken cancellationToken = default);
        Task<IEnumerable<Ad>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        Task<PaginatedDto<Ad>> GetPaginatedAsync(
            string? query = null,
            Guid? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? city = null,
            string? country = null,
            int page = 1,
            int limit = 12,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default);
        Task<bool> UserOwnsAdAsync(Guid adId, Guid userId, CancellationToken cancellationToken = default);

        // Admin-specific methods
        Task<PaginatedDto<Ad>> GetAdsForAdminAsync(AdminAdListRequest request, CancellationToken cancellationToken = default);
        Task<Ad?> GetAdForAdminAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Ad>> GetAdsByUserIdForAdminAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Dictionary<AdStatus, int>> GetAdCountByStatusAsync(CancellationToken cancellationToken = default);
        Task<int> GetAdCountCreatedBetweenAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
        Task<decimal> GetTotalAdValueAsync(CancellationToken cancellationToken = default);
        Task<decimal> GetAverageAdPriceAsync(CancellationToken cancellationToken = default);
    }
}