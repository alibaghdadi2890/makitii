using Makitii.Domain.Common;

namespace Makitii.Application.Features.AnonymousTracking.Services
{
    public interface IAnonymousTrackingBackgroundService
    {
        Task<Result> RunMaintenanceAsync();
        Task<Result> RecalculateAllInterestScoresAsync();
        Task<Result> CleanupExpiredDataAsync();
        Task<Result> UpdateTrendingCategoriesAsync();
        Task<Result> GenerateAnalyticsSnapshotsAsync();
    }
}