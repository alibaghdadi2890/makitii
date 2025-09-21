using Carter;
using FluentValidation;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Features.Organizations.DTOs;
using Makitii.Application.Features.Organizations.Services;
using Makitii.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Makitii.Admin.API.Features.Organizations
{
    public class OrganizationRequestsAdminModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/admin/organization-requests")
                .WithTags("Admin - Organization Requests")
                .RequireAuthorization(Policies.Admin);

            // List all organization requests
            group.MapGet("/", GetAllOrganizationRequests)
                .WithName("GetAllOrganizationRequestsForAdmin")
                .WithSummary("Get all organization requests")
                .WithDescription("Retrieves paginated list of organization requests with filtering and sorting options");

            // Get specific organization request
            group.MapGet("/{id:guid}", GetOrganizationRequestById)
                .WithName("GetOrganizationRequestForAdmin")
                .WithSummary("Get organization request by ID")
                .WithDescription("Retrieves a specific organization request by its ID with all details");

            // Get pending organization requests
            group.MapGet("/pending", GetPendingOrganizationRequests)
                .WithName("GetPendingOrganizationRequestsForAdmin")
                .WithSummary("Get pending organization requests")
                .WithDescription("Retrieves all pending organization requests awaiting admin review");

            // Approve organization request
            group.MapPut("/{id:guid}/approve", ApproveOrganizationRequest)
                .WithName("ApproveOrganizationRequestForAdmin")
                .WithSummary("Approve organization request")
                .WithDescription("Approves a pending organization request and creates the organization");

            // Reject organization request
            group.MapPut("/{id:guid}/reject", RejectOrganizationRequest)
                .WithName("RejectOrganizationRequestForAdmin")
                .WithSummary("Reject organization request")
                .WithDescription("Rejects a pending organization request with reason");

            // Get organization request statistics
            group.MapGet("/statistics", GetOrganizationRequestStatistics)
                .WithName("GetOrganizationRequestStatisticsForAdmin")
                .WithSummary("Get organization request statistics")
                .WithDescription("Retrieves comprehensive organization request statistics for admin dashboard");
        }

        private static async Task<IResult> GetAllOrganizationRequests(
            IOrganizationRequestService requestService,
            int page = 1,
            int limit = 20,
            string? search = null,
            OrganizationRequestStatus? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? sortBy = null,
            string? sortOrder = "desc")
        {
            var result = await requestService.GetPaginatedAsync(
                page, limit, search, status, fromDate, toDate, sortBy, sortOrder);
            var res = result.ToHttpResult();
            return res;
        }

        private static async Task<IResult> GetOrganizationRequestById(
            Guid id,
            IOrganizationRequestService requestService)
        {
            var result = await requestService.GetByIdAsync(id);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetPendingOrganizationRequests(
            IOrganizationRequestService requestService)
        {
            var result = await requestService.GetPendingRequestsAsync();
            return result.ToHttpResult();
        }

        private static async Task<IResult> ApproveOrganizationRequest(
            Guid id,
            ApproveOrganizationRequestRequest request,
            IOrganizationRequestService requestService,
            IValidator<ApproveOrganizationRequestRequest> validator,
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

            var result = await requestService.ApproveRequestAsync(id, request, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> RejectOrganizationRequest(
            Guid id,
            RejectOrganizationRequestRequest request,
            IOrganizationRequestService requestService,
            IValidator<RejectOrganizationRequestRequest> validator,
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

            var result = await requestService.RejectRequestAsync(id, request, adminId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetOrganizationRequestStatistics(
            IOrganizationRequestService requestService)
        {
            var result = await requestService.GetStatisticsAsync();
            return result.ToHttpResult();
        }
    }
}