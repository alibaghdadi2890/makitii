using Makitii.Application.Features.Ads.DTOs;
using Makitii.Application.Features.Users.DTOs;

namespace Makitii.Application.Features.Analytics.DTOs
{
    public class AnalyticsOverviewDto
    {
        public AdStatisticsDto AdStatistics { get; set; } = new AdStatisticsDto();
        public UserStatisticsDto UserStatistics { get; set; } = new UserStatisticsDto();
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}