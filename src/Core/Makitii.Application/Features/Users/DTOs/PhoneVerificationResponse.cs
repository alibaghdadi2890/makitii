namespace Makitii.Application.Features.Users.DTOs
{
    public class PhoneVerificationResponse
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public bool CodeSent { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}