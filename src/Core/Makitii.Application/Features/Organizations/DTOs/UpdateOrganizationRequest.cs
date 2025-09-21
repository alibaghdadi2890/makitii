using System.ComponentModel.DataAnnotations;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.DTOs
{
    public class UpdateOrganizationRequest
    {
        [Required]
        [StringLength(255, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(2000, MinimumLength = 10)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string ContactPhone { get; set; } = string.Empty;

        [Url]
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

        /// <summary>
        /// Temporary ID of uploaded logo image. If provided, will be processed during update.
        /// </summary>
        public string? LogoTempId { get; set; }

        public OrganizationStatus? Status { get; set; }
        public string? SuspensionReason { get; set; }
    }
}