using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Ads.DTOs
{
    public class UpdateAdStatusRequest
    {
        public AdStatus Status { get; set; }
        public string? ModerationNotes { get; set; }
        public string? RejectionReason { get; set; }
    }
}