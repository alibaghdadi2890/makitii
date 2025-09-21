using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Users.Services
{
    public interface IUserRegistrationService
    {
        Task<Result<UserProfileDto>> RegisterUserWithTransactionAsync(RegisterUserRequest request, CancellationToken cancellationToken = default);
        Task<Result<UserProfileDto>> RegisterUserWithPhoneWithTransactionAsync(RegisterUserWithPhoneRequest request, CancellationToken cancellationToken = default);
    }
}