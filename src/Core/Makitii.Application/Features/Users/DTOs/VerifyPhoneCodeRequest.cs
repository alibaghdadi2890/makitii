namespace Makitii.Application.Features.Users.DTOs
{
    public class VerifyPhoneCodeRequest
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string VerificationCode { get; set; } = string.Empty;
    }
}