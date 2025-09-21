using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Ads.DTOs
{
    public class AdminAdListRequest
    {
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 20;
        public string? Search { get; set; }
        public AdStatus? Status { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? UserId { get; set; }
        public string? SortBy { get; set; } = "CreatedAt";
        public string? SortOrder { get; set; } = "desc";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public bool IncludeDeleted { get; set; } = false;
    }
}