using Carter;
using FluentValidation;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Application.Features.Users.Services;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Makitii.User.API.Features.Auth
{
    public class AuthModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/auth")
                .WithTags("Authentication")
                .AllowAnonymous();

            group.MapPost("/register", Register)
                .WithName("RegisterUser")
                .WithSummary("Register a new user")
                .WithDescription("Creates a new user account in both Keycloak and local database");

            group.MapPost("/login", Login)
                .WithName("LoginUser")
                .WithSummary("User login")
                .WithDescription("Authenticates a user and returns access tokens");

            group.MapPost("/refresh", RefreshToken)
                .WithName("RefreshToken")
                .WithSummary("Refresh access token")
                .WithDescription("Refreshes an expired access token using a valid refresh token");

            group.MapPost("/logout", Logout)
                .WithName("LogoutUser")
                .WithSummary("User logout")
                .WithDescription("Logs out a user by invalidating their refresh token");

        }

        private static async Task<IResult> Register(
            RegisterUserRequest request,
            IUserService userService,
            IValidator<RegisterUserRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(validationResult.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage).ToArray()
                    ));
            }

            var result = await userService.RegisterAsync(request);
            return result.Match<IResult>(
                onSuccess: user => Results.Created($"/api/user/profile", user),
                onFailure: error => result.ToHttpResult()
            );
        }

        private static async Task<IResult> Login(
            LoginRequest request,
            IUserService userService,
            IValidator<LoginRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(validationResult.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage).ToArray()
                    ));
            }

            var result = await userService.LoginAsync(request);
            return result.ToHttpResult();
        }

        private static async Task<IResult> RefreshToken(
            RefreshTokenRequest request,
            IUserService userService,
            IValidator<RefreshTokenRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(validationResult.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage).ToArray()
                    ));
            }

            var result = await userService.RefreshTokenAsync(request);
            return result.ToHttpResult();
        }

        private static async Task<IResult> Logout(
            LogoutRequest request,
            IUserService userService,
            IValidator<LogoutRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(validationResult.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage).ToArray()
                    ));
            }

            var result = await userService.LogoutAsync(request);
            return result.ToHttpResult();
        }
    }
}