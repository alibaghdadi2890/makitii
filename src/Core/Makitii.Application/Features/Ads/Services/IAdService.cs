using Makitii.Application.Features.Ads.DTOs;
using Makitii.Domain.Common;
using Makitii.Application.Common.DTOs;

namespace Makitii.Application.Features.Ads.Services
{
    public interface IAdService
    {
        Task<Result<PaginatedDto<AdDto>>> GetAdsAsync(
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
        Task<Result<AdDto>> CreateAdAsync(CreateAdRequest request, Guid userId, CancellationToken cancellationToken = default);
        Task<Result<AdDto>> CreateOrganizationAdAsync(CreateAdRequest request, Guid organizationId, Guid adminUserId, CancellationToken cancellationToken = default);
        Task<Result<AdDto>> GetAdByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<AdDto>> GetAdBySlugAsync(string slug, CancellationToken cancellationToken = default);
        Task<Result<AdDto>> UpdateAdAsync(Guid id, UpdateAdRequest request, Guid userId, CancellationToken cancellationToken = default);
        Task<Result> DeleteAdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<AdDto>>> GetUserAdsAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<AdDto>>> GetAdsByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);
        Task<Result<PaginatedDto<AdDto>>> GetOrganizationAdsAsync(Guid organizationId, int page = 1, int limit = 12, CancellationToken cancellationToken = default);
        Task<Result<AdDto>> PublishAdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
        Task<Result> IncrementViewCountAsync(Guid id, string? ipAddress = null, CancellationToken cancellationToken = default);
        Task<Result> TrackAdViewAsync(Guid id, TrackAdViewRequest request, CancellationToken cancellationToken = default);
    }
}