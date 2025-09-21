using System.ComponentModel.DataAnnotations;

namespace Makitii.Application.Features.Organizations.DTOs
{
    public class CreateOrganizationRequestRequest
    {
        [Required]
        [StringLength(255, MinimumLength = 2)]
        public string OrganizationName { get; set; } = string.Empty;

        [Required]
        [StringLength(2000, MinimumLength = 10)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string ContactPhone { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Comments { get; set; }
    }
}