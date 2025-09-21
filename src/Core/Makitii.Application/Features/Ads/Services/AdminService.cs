using Makitii.Application.Common.DTOs;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Ads.DTOs;
using Makitii.Application.Features.Ads.Mapping;
using Makitii.Domain.Common;
using Makitii.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Makitii.Application.Features.Ads.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdRepository _adRepository;
        private readonly ILogger<AdminService> _logger;

        public AdminService(IAdRepository adRepository, ILogger<AdminService> logger)
        {
            _adRepository = adRepository;
            _logger = logger;
        }

        public async Task<Result<PaginatedDto<AdminAdDto>>> GetAllAdsForAdminAsync(AdminAdListRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting ads for admin with request: {@Request}", request);

                var result = await _adRepository.GetAdsForAdminAsync(request, cancellationToken);

                var adminAds = result.Data.Select(ad => ad.ToAdminDto()).ToList();

                var paginatedResult = new PaginatedDto<AdminAdDto>
                {
                    Data = adminAds,
                    TotalCount = result.TotalCount,
                    PageNumber = result.PageNumber,
                    PageSize = result.PageSize,
                    TotalPages = result.TotalPages
                };

                return Result<PaginatedDto<AdminAdDto>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ads for admin");
                return Result<PaginatedDto<AdminAdDto>>.Failure("Failed to retrieve ads for admin");
            }
        }

        public async Task<Result<AdminAdDto>> GetAdForAdminAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting ad {AdId} for admin", id);

                var ad = await _adRepository.GetAdForAdminAsync(id, cancellationToken);

                if (ad == null)
                {
                    return Result<AdminAdDto>.Failure("Ad not found");
                }

                var adminAdDto = ad.ToAdminDto();
                return Result<AdminAdDto>.Success(adminAdDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ad {AdId} for admin", id);
                return Result<AdminAdDto>.Failure("Failed to retrieve ad for admin");
            }
        }

        public async Task<Result<AdminAdDto>> ApproveAdAsync(Guid id, string adminId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Approving ad {AdId} by admin {AdminId}", id, adminId);

                var ad = await _adRepository.GetByIdAsync(id, cancellationToken);

                if (ad == null)
                {
                    return Result<AdminAdDto>.Failure("Ad not found");
                }

                if (ad.Status != AdStatus.PendingApproval)
                {
                    return Result<AdminAdDto>.Failure("Only pending ads can be approved");
                }

                ad.Status = AdStatus.Approved;
                ad.ApprovedAt = DateTime.UtcNow;
                ad.ApprovedBy = adminId;
                ad.PublishedAt = DateTime.UtcNow;
                
                // Clear any rejection data
                ad.RejectionReason = null;
                ad.RejectedAt = null;
                ad.RejectedBy = null;

                var updatedAd = await _adRepository.UpdateAsync(ad, cancellationToken);
                var adminAdDto = updatedAd.ToAdminDto();

                _logger.LogInformation("Ad {AdId} approved successfully by admin {AdminId}", id, adminId);
                return Result<AdminAdDto>.Success(adminAdDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving ad {AdId} by admin {AdminId}", id, adminId);
                return Result<AdminAdDto>.Failure("Failed to approve ad");
            }
        }

        public async Task<Result<AdminAdDto>> RejectAdAsync(Guid id, string adminId, string? reason = null, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Rejecting ad {AdId} by admin {AdminId} with reason: {Reason}", id, adminId, reason);

                var ad = await _adRepository.GetByIdAsync(id, cancellationToken);

                if (ad == null)
                {
                    return Result<AdminAdDto>.Failure("Ad not found");
                }

                if (ad.Status != AdStatus.PendingApproval)
                {
                    return Result<AdminAdDto>.Failure("Only pending ads can be rejected");
                }

                ad.Status = AdStatus.Rejected;
                ad.RejectedAt = DateTime.UtcNow;
                ad.RejectedBy = adminId;
                ad.RejectionReason = reason;
                
                // Clear any approval data
                ad.ApprovedAt = null;
                ad.ApprovedBy = null;
                ad.PublishedAt = null;

                var updatedAd = await _adRepository.UpdateAsync(ad, cancellationToken);
                var adminAdDto = updatedAd.ToAdminDto();

                _logger.LogInformation("Ad {AdId} rejected successfully by admin {AdminId}", id, adminId);
                return Result<AdminAdDto>.Success(adminAdDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting ad {AdId} by admin {AdminId}", id, adminId);
                return Result<AdminAdDto>.Failure("Failed to reject ad");
            }
        }

        public async Task<Result<AdminAdDto>> UpdateAdStatusAsync(Guid id, UpdateAdStatusRequest request, string adminId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Updating ad {AdId} status to {Status} by admin {AdminId}", id, request.Status, adminId);

                var ad = await _adRepository.GetByIdAsync(id, cancellationToken);

                if (ad == null)
                {
                    return Result<AdminAdDto>.Failure("Ad not found");
                }

                ad.Status = request.Status;

                switch (request.Status)
                {
                    case AdStatus.Approved:
                        ad.ApprovedAt = DateTime.UtcNow;
                        ad.ApprovedBy = adminId;
                        ad.PublishedAt = DateTime.UtcNow;
                        // Clear rejection data
                        ad.RejectionReason = null;
                        ad.RejectedAt = null;
                        ad.RejectedBy = null;
                        break;

                    case AdStatus.Rejected:
                        ad.RejectedAt = DateTime.UtcNow;
                        ad.RejectedBy = adminId;
                        ad.RejectionReason = request.RejectionReason;
                        // Clear approval data
                        ad.ApprovedAt = null;
                        ad.ApprovedBy = null;
                        ad.PublishedAt = null;
                        break;

                    case AdStatus.PendingApproval:
                        // Clear both approval and rejection data
                        ad.ApprovedAt = null;
                        ad.ApprovedBy = null;
                        ad.RejectedAt = null;
                        ad.RejectedBy = null;
                        ad.RejectionReason = null;
                        ad.PublishedAt = null;
                        break;
                }

                var updatedAd = await _adRepository.UpdateAsync(ad, cancellationToken);
                var adminAdDto = updatedAd.ToAdminDto();

                _logger.LogInformation("Ad {AdId} status updated successfully to {Status} by admin {AdminId}", id, request.Status, adminId);
                return Result<AdminAdDto>.Success(adminAdDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ad {AdId} status by admin {AdminId}", id, adminId);
                return Result<AdminAdDto>.Failure("Failed to update ad status");
            }
        }

        public async Task<Result> DeleteAdAsync(Guid id, string adminId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Deleting ad {AdId} by admin {AdminId}", id, adminId);

                var ad = await _adRepository.GetByIdAsync(id, cancellationToken);

                if (ad == null)
                {
                    return Result.Failure("Ad not found");
                }

                await _adRepository.DeleteAsync(id, cancellationToken);

                _logger.LogInformation("Ad {AdId} deleted successfully by admin {AdminId}", id, adminId);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting ad {AdId} by admin {AdminId}", id, adminId);
                return Result.Failure("Failed to delete ad");
            }
        }

        public async Task<Result<IEnumerable<AdminAdDto>>> GetAdsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting ads for user {UserId} for admin view", userId);

                var ads = await _adRepository.GetAdsByUserIdForAdminAsync(userId, cancellationToken);
                var adminAds = ads.Select(ad => ad.ToAdminDto()).ToList();

                return Result<IEnumerable<AdminAdDto>>.Success(adminAds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ads for user {UserId} for admin", userId);
                return Result<IEnumerable<AdminAdDto>>.Failure("Failed to retrieve user ads for admin");
            }
        }

        public async Task<Result<AdStatisticsDto>> GetAdStatisticsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting ad statistics for admin dashboard");

                var now = DateTime.UtcNow;
                var today = now.Date;
                var thisWeek = today.AddDays(-(int)today.DayOfWeek);
                var thisMonth = new DateTime(now.Year, now.Month, 1);

                var adsCount = await _adRepository.GetAdCountByStatusAsync(cancellationToken);

                var statistics = new AdStatisticsDto
                {
                    TotalAds = adsCount.Values.Sum(),
                    
                    PendingAds = adsCount.GetValueOrDefault(AdStatus.PendingApproval),
                    ApprovedAds = adsCount.GetValueOrDefault(AdStatus.Approved),
                    RejectedAds = adsCount.GetValueOrDefault(AdStatus.Rejected),
                    DraftAds = adsCount.GetValueOrDefault(AdStatus.Draft),
                    ExpiredAds = adsCount.GetValueOrDefault(AdStatus.Expired),
                    SoldAds = adsCount.GetValueOrDefault(AdStatus.Sold),
                    
                    AdsCreatedToday = await _adRepository.GetAdCountCreatedBetweenAsync(DateTimeUtility.EnsureUtc(today), DateTimeUtility.EnsureUtc(today.AddDays(1)), cancellationToken),
                    AdsCreatedThisWeek = await _adRepository.GetAdCountCreatedBetweenAsync(DateTimeUtility.EnsureUtc(thisWeek), DateTimeUtility.EnsureUtc(thisWeek.AddDays(7)), cancellationToken),
                    AdsCreatedThisMonth = await _adRepository.GetAdCountCreatedBetweenAsync(DateTimeUtility.EnsureUtc(thisMonth.AddMonths(1)), DateTimeUtility.EnsureUtc(thisMonth.AddMonths(1)), cancellationToken),
                    
                    TotalValue = await _adRepository.GetTotalAdValueAsync(cancellationToken),
                    AveragePrice = await _adRepository.GetAverageAdPriceAsync(cancellationToken)
                };

                return Result<AdStatisticsDto>.Success(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ad statistics for admin");
                return Result<AdStatisticsDto>.Failure("Failed to retrieve ad statistics");
            }
        }
    }
}