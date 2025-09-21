using System.ComponentModel.DataAnnotations;

namespace Makitii.Application.Features.Organizations.DTOs
{
    public class CreateOrganizationRequest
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
        public string? LogoTempId { get; set; }

        // Initial member to add (usually the creator)
        public Guid? InitialMemberId { get; set; }
    }
}