namespace Makitii.Application.Features.Users.DTOs
{
    public class UpdateUserStatusRequest
    {
        public bool IsActive { get; set; }
        public string? DeactivationReason { get; set; }
    }
}