using Carter;
using FluentValidation;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Ads.DTOs;

namespace Makitii.User.API.Features.Ads
{
    public class ImageUploadModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/images")
                .WithTags("Image Upload")
                .RequireAuthorization();

            group.MapPost("/upload", UploadImage)
                .WithName("UploadImage")
                .WithSummary("Upload an image")
                .WithDescription("Uploads an image and returns the image URL")
                .DisableAntiforgery(); // Needed for file uploads

            group.MapDelete("/temp/{tempId}", DeleteTempImage)
                .WithName("DeleteTempImage")
                .WithSummary("Delete a temporary image")
                .WithDescription("Deletes a temporary uploaded image by temp ID");

            group.MapDelete("/permanent/{fileName}", DeletePermanentImage)
                .WithName("DeletePermanentImage")
                .WithSummary("Delete a permanent image")
                .WithDescription("Deletes a permanent uploaded image");
        }

        private static async Task<IResult> UploadImage(
            IFormFile file,
            IImageUploadService imageUploadService,
            IValidator<AdImageUploadRequest> validator)
        {
            var request = new AdImageUploadRequest
            {
                File = file,
                IsPrimary = false,
                DisplayOrder = 0
            };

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

            var result = await imageUploadService.UploadToTempAsync(file);
            return result.Match<IResult>(
                onSuccess: metadata => Results.Ok(metadata),
                onFailure: error => result.ToHttpResult()
            );
        }

        private static async Task<IResult> DeleteTempImage(
            string tempId,
            IImageUploadService imageUploadService)
        {
            var result = await imageUploadService.DeleteTempImageAsync(tempId);
            return result.ToHttpResult();
        }

        private static async Task<IResult> DeletePermanentImage(
            string fileName,
            IImageUploadService imageUploadService)
        {
            var imageUrl = $"/uploads/images/{fileName}";
            var result = await imageUploadService.DeletePermanentImageAsync(imageUrl);
            return result.ToHttpResult();
        }
    }
}