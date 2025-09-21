namespace Makitii.Application.Features.Users.DTOs
{
    public class RegisterUserWithPhoneRequest
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
    }
}