using System.ComponentModel.DataAnnotations;

namespace Makitii.Application.Features.Organizations.DTOs
{
    public class ApproveOrganizationRequestRequest
    {
        [StringLength(1000)]
        public string? Comments { get; set; }

        [StringLength(500)]
        public string? Website { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [EmailAddress]
        [StringLength(255)]
        public string? ContactEmail { get; set; }

        [StringLength(500)]
        public string? LogoUrl { get; set; }
    }
}