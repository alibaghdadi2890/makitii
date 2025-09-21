namespace Makitii.Application.Features.Users.DTOs
{
    public class LoginWithPhoneRequest
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}