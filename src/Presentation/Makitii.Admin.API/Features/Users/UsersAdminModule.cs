using Carter;
using FluentValidation;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Application.Features.Users.Services;
using Makitii.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Makitii.Admin.API.Features.Users
{
    public class UsersAdminModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/admin/users")
                .WithTags("Admin - Users")
                .RequireAuthorization(Policies.Admin);

            // List all users for admin
            group.MapGet("/", GetAllUsers)
                .WithName("GetAllUsersForAdmin")
                .WithSummary("Get all users for admin")
                .WithDescription("Retrieves paginated list of all users with filtering and sorting options for admin");

            // Get specific user for admin
            group.MapGet("/{id:guid}", GetUserById)
                .WithName("GetUserForAdmin")
                .WithSummary("Get user by ID for admin")
                .WithDescription("Retrieves a specific user by its ID with all admin details");

            // Update user status (activate/deactivate)
            group.MapPut("/{id:guid}/status", UpdateUserStatus)
                .WithName("UpdateUserStatusForAdmin")
                .WithSummary("Update user status")
                .WithDescription("Activates or deactivates a user account");

            // Activate user
            group.MapPut("/{id:guid}/activate", ActivateUser)
                .WithName("ActivateUserForAdmin")
                .WithSummary("Activate user")
                .WithDescription("Activates a user account");

            // Deactivate user
            group.MapPut("/{id:guid}/deactivate", DeactivateUser)
                .WithName("DeactivateUserForAdmin")
                .WithSummary("Deactivate user")
                .WithDescription("Deactivates a user account with optional reason");

            // Delete user
            group.MapDelete("/{id:guid}", DeleteUser)
                .WithName("DeleteUserForAdmin")
                .WithSummary("Delete user")
                .WithDescription("Permanently deletes a user account and all associated data");

            // Get user statistics
            group.MapGet("/statistics", GetUserStatistics)
                .WithName("GetUserStatisticsForAdmin")
                .WithSummary("Get user statistics")
                .WithDescription("Retrieves comprehensive user statistics for admin dashboard");
        }

        private static async Task<IResult> GetAllUsers(
            IAdminUserService adminUserService,
            int page = 1,
            int limit = 20,
            string? search = null,
            bool? isActive = null,
            UserRole? role = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            string? fromDate = null,
            string? toDate = null,
            bool includeDeleted = false)
        {
            var request = new AdminUserListRequest
            {
                Page = page,
                Limit = limit,
                Search = search,
                IsActive = isActive,
                Role = role,
                SortBy = sortBy,
                SortOrder = sortOrder,
                FromDate = string.IsNullOrWhiteSpace(fromDate) ? null : DateTime.Parse(fromDate),
                ToDate = string.IsNullOrWhiteSpace(toDate) ? null : DateTime.Parse(toDate),
                IncludeDeleted = includeDeleted
            };

            var result = await adminUserService.GetAllUsersForAdminAsync(request);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetUserById(
            Guid id,
            IAdminUserService adminUserService)
        {
            var result = await adminUserService.GetUserForAdminAsync(id);
            return result.ToHttpResult();
        }

        private static async Task<IResult> UpdateUserStatus(
            Guid id,
            UpdateUserStatusRequest request,
            IAdminUserService adminUserService,
            IValidator<UpdateUserStatusRequest> validator,
            HttpContext context)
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

            // Get admin ID from current user
            var adminId = context.User.GetUserId() ?? "system";

            var result = await adminUserService.UpdateUserStatusAsync(id, request, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> ActivateUser(
            Guid id,
            IAdminUserService adminUserService,
            HttpContext context)
        {
            // Get admin ID from current user
            var adminId = context.User.GetUserId() ?? "system";

            var result = await adminUserService.ActivateUserAsync(id, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> DeactivateUser(
            Guid id,
            IAdminUserService adminUserService,
            HttpContext context,
            string? reason = null)
        {
            // Get admin ID from current user
            var adminId = context.User.GetUserId() ?? "system";

            var result = await adminUserService.DeactivateUserAsync(id, adminId, reason);
            return result.ToHttpResult();
        }

        private static async Task<IResult> DeleteUser(
            Guid id,
            IAdminUserService adminUserService,
            HttpContext context)
        {
            // Get admin ID from current user
            var adminId = context.User.GetUserId() ?? "system";

            var result = await adminUserService.DeleteUserAsync(id, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetUserStatistics(
            IAdminUserService adminUserService)
        {
            var result = await adminUserService.GetUserStatisticsAsync();
            return result.ToHttpResult();
        }
    }
}