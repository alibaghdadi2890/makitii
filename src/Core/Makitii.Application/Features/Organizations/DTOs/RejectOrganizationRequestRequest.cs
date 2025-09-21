using System.ComponentModel.DataAnnotations;

namespace Makitii.Application.Features.Organizations.DTOs
{
    public class RejectOrganizationRequestRequest
    {
        [Required]
        [StringLength(1000, MinimumLength = 5)]
        public string RejectionReason { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Comments { get; set; }
    }
}