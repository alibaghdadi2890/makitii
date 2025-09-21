using Makitii.Application.Features.Ads.DTOs;
using Makitii.Application.Common.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Ads.Services
{
    public interface IAdminService
    {
        Task<Result<PaginatedDto<AdminAdDto>>> GetAllAdsForAdminAsync(AdminAdListRequest request, CancellationToken cancellationToken = default);
        Task<Result<AdminAdDto>> GetAdForAdminAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<AdminAdDto>> ApproveAdAsync(Guid id, string adminId, CancellationToken cancellationToken = default);
        Task<Result<AdminAdDto>> RejectAdAsync(Guid id, string adminId, string? reason = null, CancellationToken cancellationToken = default);
        Task<Result<AdminAdDto>> UpdateAdStatusAsync(Guid id, UpdateAdStatusRequest request, string adminId, CancellationToken cancellationToken = default);
        Task<Result> DeleteAdAsync(Guid id, string adminId, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<AdminAdDto>>> GetAdsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Result<AdStatisticsDto>> GetAdStatisticsAsync(CancellationToken cancellationToken = default);
    }
}