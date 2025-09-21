using FluentValidation;
using Makitii.Application.Features.Ads.DTOs;
using Microsoft.AspNetCore.Http;

namespace Makitii.Application.Features.Ads.Validators
{
    public class AdImageRequestValidator : AbstractValidator<AdImageRequest>
    {
        private static readonly string[] AllowedImageTypes = { "image/jpeg", "image/jpg", "image/png", "image/webp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

        public AdImageRequestValidator()
        {
            RuleFor(x => x.FileName)
                .NotEmpty().WithMessage("File name is required")
                .MaximumLength(255).WithMessage("File name must not exceed 255 characters");

            RuleFor(x => x.ContentType)
                .NotEmpty().WithMessage("Content type is required")
                .Must(BeValidImageType).WithMessage($"Content type must be one of: {string.Join(", ", AllowedImageTypes)}");

            RuleFor(x => x.FileSize)
                .GreaterThan(0).WithMessage("File size must be greater than 0")
                .LessThanOrEqualTo(MaxFileSize).WithMessage($"File size must not exceed {MaxFileSize / (1024 * 1024)}MB");

            RuleFor(x => x.ImageData)
                .NotEmpty().WithMessage("Image data is required");

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0).WithMessage("Display order must be 0 or greater");

            RuleFor(x => x.AltText)
                .MaximumLength(255).WithMessage("Alt text must not exceed 255 characters")
                .When(x => !string.IsNullOrEmpty(x.AltText));
        }

        private static bool BeValidImageType(string contentType)
        {
            return AllowedImageTypes.Contains(contentType.ToLowerInvariant());
        }
    }

    public class AdImageUploadRequestValidator : AbstractValidator<AdImageUploadRequest>
    {
        private static readonly string[] AllowedImageTypes = { "image/jpeg", "image/jpg", "image/png", "image/webp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

        public AdImageUploadRequestValidator()
        {
            RuleFor(x => x.File)
                .NotNull().WithMessage("File is required")
                .Must(BeValidImageFile).WithMessage($"File must be an image of type: {string.Join(", ", AllowedImageTypes)}")
                .Must(BeValidSize).WithMessage($"File size must not exceed {MaxFileSize / (1024 * 1024)}MB");

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0).WithMessage("Display order must be 0 or greater");

            RuleFor(x => x.AltText)
                .MaximumLength(255).WithMessage("Alt text must not exceed 255 characters")
                .When(x => !string.IsNullOrEmpty(x.AltText));
        }

        private static bool BeValidImageFile(IFormFile? file)
        {
            if (file == null) return false;
            return AllowedImageTypes.Contains(file.ContentType.ToLowerInvariant());
        }

        private static bool BeValidSize(IFormFile? file)
        {
            if (file == null) return false;
            return file.Length <= MaxFileSize;
        }
    }
}