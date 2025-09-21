using Makitii.Application.Features.Users.DTOs;

namespace Makitii.Application.Features.Ads.DTOs
{
    public class AdminAdDto : AdDto
    {
        public new UserProfileDto User { get; set; } = null!;
        public string? RejectionReason { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string? RejectedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ModerationNotes { get; set; }
        public DateTime? ModeratedAt { get; set; }
        public string? ModeratedBy { get; set; }
    }
}