using Makitii.Application.Features.Ads.DTOs;
using Makitii.Domain.Common;
using Microsoft.AspNetCore.Http;

namespace Makitii.Application.Common.Interfaces
{
    public interface IImageUploadService
    {
        Task<Result<ImageMetadataDto>> UploadToTempAsync(IFormFile file, CancellationToken cancellationToken = default);
        Task<Result<ImageMetadataDto>> UploadToTempAsync(byte[] imageData, string fileName, string contentType, CancellationToken cancellationToken = default);
        Task<Result<UploadedImageInfo>> MoveImageToPermanentAsync(string tempId, CancellationToken cancellationToken = default);
        Task<Result<UploadedImageInfo>> MoveLogoToPermanentAsync(string tempImageId, CancellationToken cancellationToken = default);
        Task<Result<UploadedImageInfo>> MoveToLogoAsync(string tempId, CancellationToken cancellationToken = default);
        Task<Result> ValidateTempImageAsync(string tempId, CancellationToken cancellationToken = default);
        Task<Result> DeleteTempImageAsync(string tempId, CancellationToken cancellationToken = default);
        Task<Result> DeletePermanentImageAsync(string imageUrl, CancellationToken cancellationToken = default);
        Task<Result> DeleteLogoAsync(string logoUrl, CancellationToken cancellationToken = default);
        Task<Result> CleanupExpiredTempImagesAsync(CancellationToken cancellationToken = default);
    }

    public class UploadedImageInfo
    {
        public string ImageUrl { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
    }
}