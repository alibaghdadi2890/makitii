using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Users.DTOs
{
    public class AdminUserListRequest
    {
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 20;
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
        public UserRole? Role { get; set; }
        public string? SortBy { get; set; } = "CreatedAt";
        public string? SortOrder { get; set; } = "desc";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public bool IncludeDeleted { get; set; } = false;
    }
}