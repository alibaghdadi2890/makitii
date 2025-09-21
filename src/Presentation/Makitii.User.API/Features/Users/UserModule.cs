using Carter;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Users.Services;
using Microsoft.AspNetCore.Authorization;

namespace Makitii.User.API.Features.Users
{
    public class UserModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/user")
                .WithTags("User Profile")
                .RequireAuthorization(Policies.User);

            group.MapGet("/profile", GetProfile)
                .WithName("GetUserProfile")
                .WithSummary("Get user profile")
                .WithDescription("Retrieves the authenticated user's profile information");
        }

        private static async Task<IResult> GetProfile(
            ICurrentUserService currentUserService,
            IUserService userService)
        {
            var keycloakId = currentUserService.UserId;
            if (string.IsNullOrEmpty(keycloakId))
            {
                return Results.Unauthorized();
            }

            var result = await userService.GetUserProfileAsync(keycloakId);
            return result.ToHttpResult();
        }
    }
}