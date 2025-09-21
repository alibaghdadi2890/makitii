namespace Makitii.Application.Features.Users.DTOs
{
    public class LogoutRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}