using System.ComponentModel.DataAnnotations;
using Makitii.Domain.Enums;

namespace Makitii.Application.Features.Organizations.DTOs
{
    public class AddMemberRequest
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public OrganizationMemberRole Role { get; set; } = OrganizationMemberRole.Member;
    }
}