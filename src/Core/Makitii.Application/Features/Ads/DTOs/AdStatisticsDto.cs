namespace Makitii.Application.Features.Ads.DTOs
{
    public class AdStatisticsDto
    {
        public int TotalAds { get; set; }
        public int PendingAds { get; set; }
        public int ApprovedAds { get; set; }
        public int RejectedAds { get; set; }
        public int DraftAds { get; set; }
        public int ExpiredAds { get; set; }
        public int SoldAds { get; set; }
        public int DeletedAds { get; set; }
        public int AdsCreatedToday { get; set; }
        public int AdsCreatedThisWeek { get; set; }
        public int AdsCreatedThisMonth { get; set; }
        public decimal TotalValue { get; set; }
        public decimal AveragePrice { get; set; }
    }
}