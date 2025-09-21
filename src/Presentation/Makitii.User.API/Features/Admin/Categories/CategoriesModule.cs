using Carter;
using Makitii.Application.Common.Authorization;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Features.Categories.DTOs;
using Makitii.Application.Features.Categories.Services;
using Microsoft.AspNetCore.Authorization;

namespace Makitii.User.API.Features.Admin.Categories
{
    public class CategoriesModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/admin/categories")
                .WithTags("Categories")
                .RequireAuthorization(Policies.Admin);

            group.MapGet("/", GetAllCategories)
                .WithName("GetAdminAllCategories")
                .WithSummary("Get all categories")
                .WithDescription("Retrieves all categories with optional inactive categories included");

            group.MapGet("/root", GetRootCategories)
                .WithName("GetAdminRootCategories")
                .WithSummary("Get root categories")
                .WithDescription("Retrieves all root categories with their subcategories");

            group.MapGet("/{id:guid}", GetCategoryById)
                .WithName("GetAdminCategoryById")
                .WithSummary("Get category by ID")
                .WithDescription("Retrieves a specific category by its ID including properties");

            group.MapGet("/slug/{slug}", GetCategoryBySlug)
                .WithName("GetAdminCategoryBySlug")
                .WithSummary("Get category by slug")
                .WithDescription("Retrieves a specific category by its slug including properties");

            group.MapGet("/{parentId:guid}/subcategories", GetSubCategories)
                .WithName("GetAdminSubCategories")
                .WithSummary("Get subcategories")
                .WithDescription("Retrieves subcategories for a specific parent category");

            group.MapPost("/", CreateCategory)
                .WithName("CreateCategory")
                .WithSummary("Create category")
                .WithDescription("Creates a new category");

            group.MapPut("/{id:guid}", UpdateCategory)
                .WithName("UpdateCategory")
                .WithSummary("Update category")
                .WithDescription("Updates an existing category");

            group.MapDelete("/{id:guid}", DeleteCategory)
                .WithName("DeleteCategory")
                .WithSummary("Delete category")
                .WithDescription("Deletes a category");
        }

        private static async Task<IResult> GetAllCategories(
            ICategoryService categoryService,
            bool includeInactive = false)
        {
            var result = await categoryService.GetAllCategoriesAsync(includeInactive);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetRootCategories(
            ICategoryService categoryService,
            bool includeInactive = false)
        {
            var result = await categoryService.GetRootCategoriesAsync(includeInactive);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetCategoryById(
            Guid id,
            ICategoryService categoryService)
        {
            var result = await categoryService.GetCategoryByIdAsync(id);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetCategoryBySlug(
            string slug,
            ICategoryService categoryService)
        {
            var result = await categoryService.GetCategoryBySlugAsync(slug);
            return result.ToHttpResult();
        }

        private static async Task<IResult> GetSubCategories(
            Guid parentId,
            ICategoryService categoryService,
            bool includeInactive = false)
        {
            var result = await categoryService.GetSubCategoriesAsync(parentId, includeInactive);
            return result.ToHttpResult();
        }

        private static async Task<IResult> CreateCategory(
            CreateCategoryRequest request,
            ICategoryService categoryService)
        {
            var result = await categoryService.CreateCategoryAsync(request);
            return result.Match<IResult>(
                onSuccess: category => Results.Created($"/admin/categories/{category.Id}", category),
                onFailure: error => result.ToHttpResult()
            );
        }

        private static async Task<IResult> UpdateCategory(
            Guid id,
            UpdateCategoryRequest request,
            ICategoryService categoryService)
        {
            var result = await categoryService.UpdateCategoryAsync(id, request);
            return result.ToHttpResult();
        }

        private static async Task<IResult> DeleteCategory(
            Guid id,
            ICategoryService categoryService)
        {
            var result = await categoryService.DeleteCategoryAsync(id);
            return result.ToHttpResult();
        }
    }
}
