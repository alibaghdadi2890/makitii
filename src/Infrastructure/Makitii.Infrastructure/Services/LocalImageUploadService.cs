using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using Makitii.Application.Common.Configuration;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Ads.DTOs;
using Makitii.Domain.Common;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text.Json;
using Makitii.Infrastructure.Extensions;
using Makitii.Domain.Enums;

namespace Makitii.Infrastructure.Services
{
    public class LocalImageUploadService : IImageUploadService
    {
        private readonly ILogger<LocalImageUploadService> _logger;
        private readonly ImageUploadSettings _settings;
        private readonly string _tempPath;
        private readonly string _permanentPath;
        private readonly string _thumbnailPath;
        private readonly string _logoPath;

        public LocalImageUploadService(
            ILogger<LocalImageUploadService> logger,
            IOptions<ImageUploadSettings> settings)
        {
            _logger = logger;
            _settings = settings.Value;
            
            _tempPath = Path.Combine(Directory.GetCurrentDirectory(), _settings.TempPath);
            _permanentPath = Path.Combine(Directory.GetCurrentDirectory(), _settings.PermanentPath);
            _thumbnailPath = Path.Combine(Directory.GetCurrentDirectory(), _settings.ThumbnailPath);
            _logoPath = Path.Combine(Directory.GetCurrentDirectory(), _settings.LogoPath);
            
            // Ensure directories exist
            Directory.CreateDirectory(_tempPath);
            Directory.CreateDirectory(_permanentPath);
            Directory.CreateDirectory(_thumbnailPath);
            Directory.CreateDirectory(_logoPath);
        }

        public async Task<Result<ImageMetadataDto>> UploadToTempAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate file
                var validationResult = ValidateFile(file);
                if (validationResult.IsFailure)
                {
                    return Result<ImageMetadataDto>.Failure(validationResult.Error);
                }

                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream, cancellationToken);
                var imageData = memoryStream.ToArray();

                return await UploadToTempAsync(imageData, file.FileName, file.ContentType, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading image to temp: {FileName}", file.FileName);
                return Result<ImageMetadataDto>.Failure("Failed to upload image to temporary storage");
            }
        }

        public async Task<Result<ImageMetadataDto>> UploadToTempAsync(byte[] imageData, string fileName, string contentType, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate file data
                var validationResult = ValidateFileData(imageData, fileName, contentType);
                if (validationResult.IsFailure)
                {
                    return Result<ImageMetadataDto>.Failure(validationResult.Error);
                }

                var tempId = Guid.NewGuid().ToString();
                var fileExtension = Path.GetExtension(fileName);
                var tempFileName = $"{tempId}_{fileName}";
                var tempFilePath = Path.Combine(_tempPath, tempFileName);

                // Save the image to temp directory
                await File.WriteAllBytesAsync(tempFilePath, imageData, cancellationToken);

                // Get image dimensions
                var (width, height) = GetImageDimensions(imageData);

                // Generate thumbnail
                var thumbnailFileName = $"thumb_{tempFileName}";
                var thumbnailFilePath = Path.Combine(_tempPath, thumbnailFileName);
                var thumbnailResult = await GenerateThumbnailAsync(tempFilePath, thumbnailFilePath, cancellationToken);

                var metadata = new ImageMetadataDto
                {
                    TempId = tempId,
                    OriginalFileName = fileName,
                    TempFileName = tempFileName,
                    ContentType = contentType,
                    FileSize = imageData.Length,
                    Width = width,
                    Height = height,
                    TempImageUrl = $"/uploads/temp/{tempFileName}",
                    TempThumbnailUrl = thumbnailResult.IsSuccess ? $"/uploads/temp/{thumbnailFileName}" : string.Empty,
                    ExpiresAt = DateTime.UtcNow.AddHours(_settings.TempFileExpiryHours)
                };

                // Save metadata file
                var metadataJson = JsonSerializer.Serialize(metadata, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());
                var metadataFilePath = Path.Combine(_tempPath, $"{tempId}_metadata.json");
                await File.WriteAllTextAsync(metadataFilePath, metadataJson, cancellationToken);

                _logger.LogInformation("Image uploaded to temp storage: {TempId} - {FileName}", tempId, fileName);

                return Result<ImageMetadataDto>.Success(metadata);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading image to temp storage: {FileName}", fileName);
                return Result<ImageMetadataDto>.Failure("Failed to upload image to temporary storage");
            }
        }

        public async Task<Result<UploadedImageInfo>> MoveImageToPermanentAsync(string tempId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Load metadata
                var metadataFilePath = Path.GetFullPath(Path.Combine(_tempPath, $"{tempId}_metadata.json"));
                if (!File.Exists(metadataFilePath))
                {
                    return Result<UploadedImageInfo>.Failure("Temporary image metadata not found or expired");
                }

                var metadataJson = await File.ReadAllTextAsync(metadataFilePath, cancellationToken);
                var metadata = JsonSerializer.Deserialize<ImageMetadataDto>(metadataJson, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());
                
                if (metadata == null)
                {
                    return Result<UploadedImageInfo>.Failure("Invalid metadata format");
                }

                if (metadata.ExpiresAt < DateTime.UtcNow)
                {
                    // Clean up expired files
                    await DeleteTempImageAsync(tempId, cancellationToken);
                    return Result<UploadedImageInfo>.Failure("Temporary image has expired");
                }

                var tempImagePath = Path.GetFullPath(Path.Combine(_tempPath, metadata.TempFileName));
                var tempThumbnailPath = Path.GetFullPath(Path.Combine(_tempPath, $"thumb_{metadata.TempFileName}"));

                if (!File.Exists(tempImagePath))
                {
                    return Result<UploadedImageInfo>.Failure("Temporary image file not found");
                }

                // Generate permanent filenames
                var permanentFileName = $"{Guid.NewGuid()}_{metadata.OriginalFileName}";
                var permanentImagePath = Path.Combine(_permanentPath, permanentFileName);
                var permanentThumbnailPath = Path.Combine(_thumbnailPath, permanentFileName);

                // Move files to permanent storage
                File.Move(tempImagePath, permanentImagePath);
                
                string? thumbnailUrl = null;
                if (File.Exists(tempThumbnailPath))
                {
                    File.Move(tempThumbnailPath, permanentThumbnailPath);
                    thumbnailUrl = $"/uploads/thumbnails/{permanentFileName}";
                }

                // Clean up temp metadata
                File.Delete(metadataFilePath);

                var uploadedInfo = new UploadedImageInfo
                {
                    ImageUrl = $"/uploads/images/{permanentFileName}",
                    ThumbnailUrl = thumbnailUrl,
                    FileName = permanentFileName,
                    ContentType = metadata.ContentType,
                    FileSize = metadata.FileSize,
                    Width = metadata.Width,
                    Height = metadata.Height
                };

                _logger.LogInformation("Image moved to permanent storage: {TempId} -> {FileName}", tempId, permanentFileName);

                return Result<UploadedImageInfo>.Success(uploadedInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moving image to permanent storage: {TempId}", tempId);
                return Result<UploadedImageInfo>.Failure("Failed to move image to permanent storage");
            }
        }

        public async Task<Result<UploadedImageInfo>> MoveLogoToPermanentAsync(string tempImageId, CancellationToken cancellationToken = default)
        {
            var metadataFilePath = Path.GetFullPath(Path.Combine(_tempPath, $"{tempImageId}_metadata.json"));
            if(!File.Exists(metadataFilePath))
            {
                _logger.LogWarning("Temporary image metadata not found: {TempId}", tempImageId);
                return Result<UploadedImageInfo>.Failure("Image metadata not found");
            }

            var metadataJson = await File.ReadAllTextAsync(metadataFilePath, cancellationToken);
            var metadata = JsonSerializer.Deserialize<ImageMetadataDto>(metadataJson, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());

            if (metadata == null)
            {
                _logger.LogWarning("Invalid metadata format for temp image: {TempId}", tempImageId);
                return Result<UploadedImageInfo>.Failure("Invalid metadata format");
            }

            if(metadata.ExpiresAt < DateTime.UtcNow)
            {
                await DeleteTempImageAsync(tempImageId, cancellationToken);
                _logger.LogInformation("Temporary image has expired and was deleted: {TempId}", tempImageId);
                return Result<UploadedImageInfo>.Failure("Image expired");
            }

            var tempImagePath = Path.GetFullPath(Path.Combine(_tempPath, metadata.TempFileName));
            if(!File.Exists(tempImagePath))
            {
                _logger.LogWarning("Temporary image file not found: {TempId}", tempImageId);
                return Result<UploadedImageInfo>.Failure("Image not found");
            }

            var permanentFileName = $"{Guid.NewGuid()}_{metadata.OriginalFileName}";
            var permanentImagePath = Path.Combine(_logoPath, permanentFileName);

            File.Move(tempImagePath, permanentImagePath);

            File.Delete(metadataFilePath);
            File.Delete(tempImagePath);

            _logger.LogInformation("Image moved to permanent storage: {TempId} -> {FileName}", tempImagePath, permanentFileName);

            var uploadedInfo = new UploadedImageInfo
            {
                ImageUrl = $"/uploads/logos/{permanentFileName}",
                FileName = permanentFileName,
                ContentType = metadata.ContentType,
                FileSize = metadata.FileSize,
                Width = metadata.Width,
                Height = metadata.Height
            };

            return Result<UploadedImageInfo>.Success(uploadedInfo);

        }

        public async Task<Result> ValidateTempImageAsync(string tempId, CancellationToken cancellationToken = default)
        {
            try
            {
                var metadataFilePath = Path.GetFullPath(Path.Combine(_tempPath, $"{tempId}_metadata.json"));
                
                if (!File.Exists(metadataFilePath))
                {
                    return Result.Failure("Temporary image not found");
                }

                var metadataJson = await File.ReadAllTextAsync(metadataFilePath, cancellationToken);
                var metadata = JsonSerializer.Deserialize<ImageMetadataDto>(metadataJson, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());

                if (metadata == null)
                {
                    return Result.Failure("Invalid metadata");
                }

                if (metadata.ExpiresAt < DateTime.UtcNow)
                {
                    return Result.Failure("Temporary image has expired");
                }

                var tempImagePath = Path.GetFullPath(Path.Combine(_tempPath, metadata.TempFileName));
                if (!File.Exists(tempImagePath))
                {
                    return Result.Failure("Temporary image file not found");
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating temp image: {TempId}", tempId);
                return Result.Failure("Failed to validate temporary image");
            }
        }

        public async Task<Result> DeleteTempImageAsync(string tempId, CancellationToken cancellationToken = default)
        {
            try
            {
                var metadataFilePath = Path.GetFullPath(Path.Combine(_tempPath, $"{tempId}_metadata.json"));
                
                if (File.Exists(metadataFilePath))
                {
                    var metadataJson = await File.ReadAllTextAsync(metadataFilePath, cancellationToken);
                    var metadata = JsonSerializer.Deserialize<ImageMetadataDto>(metadataJson, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());

                    if (metadata != null)
                    {
                        var tempImagePath = Path.GetFullPath(Path.Combine(_tempPath, metadata.TempFileName));
                        var tempThumbnailPath = Path.GetFullPath(Path.Combine(_tempPath, $"thumb_{metadata.TempFileName}"));

                        if (File.Exists(tempImagePath)) File.Delete(tempImagePath);
                        if (File.Exists(tempThumbnailPath)) File.Delete(tempThumbnailPath);
                    }

                    File.Delete(metadataFilePath);
                }

                _logger.LogInformation("Temporary image deleted: {TempId}", tempId);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting temp image: {TempId}", tempId);
                return Result.Failure("Failed to delete temporary image");
            }
        }

        public Task<Result> DeletePermanentImageAsync(string imageUrl, CancellationToken cancellationToken = default)
        {
            try
            {
                var fileName = Path.GetFileName(imageUrl);
                var imagePath = Path.Combine(_permanentPath, fileName);
                var thumbnailPath = Path.Combine(_thumbnailPath, fileName);

                if (File.Exists(imagePath)) File.Delete(imagePath);
                if (File.Exists(thumbnailPath)) File.Delete(thumbnailPath);

                _logger.LogInformation("Permanent image deleted: {FileName}", fileName);
                return Task.FromResult(Result.Success());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting permanent image: {ImageUrl}", imageUrl);
                return Task.FromResult(Result.Failure("Failed to delete permanent image"));
            }
        }

        public Task<Result> CleanupExpiredTempImagesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var metadataFiles = Directory.GetFiles(_tempPath, "*_metadata.json");
                int cleanedCount = 0;

                foreach (var metadataFile in metadataFiles)
                {
                    try
                    {
                        var metadataJson = File.ReadAllText(metadataFile);
                        var metadata = JsonSerializer.Deserialize<ImageMetadataDto>(metadataJson, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());

                        if (metadata != null && metadata.ExpiresAt < DateTime.UtcNow)
                        {
                            DeleteTempImageAsync(metadata.TempId, cancellationToken).Wait();
                            cleanedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to process metadata file: {MetadataFile}", metadataFile);
                    }
                }

                _logger.LogInformation("Cleaned up {Count} expired temporary images", cleanedCount);
                return Task.FromResult(Result.Success());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during temp image cleanup");
                return Task.FromResult(Result.Failure("Failed to cleanup expired temporary images"));
            }
        }

        private Result ValidateFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Result.Failure("No file provided");

            if (file.Length > _settings.MaxFileSizeBytes)
                return Result.Failure($"File size exceeds maximum allowed size of {_settings.MaxFileSizeBytes / (1024 * 1024)}MB");

            if (!_settings.AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
                return Result.Failure($"File type '{file.ContentType}' is not allowed");

            return Result.Success();
        }

        private Result ValidateFileData(byte[] imageData, string fileName, string contentType)
        {
            if (imageData == null || imageData.Length == 0)
                return Result.Failure("No image data provided");

            if (imageData.Length > _settings.MaxFileSizeBytes)
                return Result.Failure($"File size exceeds maximum allowed size of {_settings.MaxFileSizeBytes / (1024 * 1024)}MB");

            if (!_settings.AllowedContentTypes.Contains(contentType.ToLowerInvariant()))
                return Result.Failure($"File type '{contentType}' is not allowed");

            if (string.IsNullOrWhiteSpace(fileName))
                return Result.Failure("File name is required");

            return Result.Success();
        }

        private async Task<Result> GenerateThumbnailAsync(string sourceImagePath, string thumbnailPath, CancellationToken cancellationToken = default)
        {
            try
            {
                using var sourceImage = Image.FromFile(sourceImagePath);
                using var thumbnail = new Bitmap(_settings.ThumbnailWidth, _settings.ThumbnailHeight);
                using var graphics = Graphics.FromImage(thumbnail);
                
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                
                graphics.DrawImage(sourceImage, 0, 0, _settings.ThumbnailWidth, _settings.ThumbnailHeight);
                
                thumbnail.Save(thumbnailPath, ImageFormat.Jpeg);

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating thumbnail: {SourcePath}", sourceImagePath);
                return Result.Failure("Failed to generate thumbnail");
            }
        }

        public async Task<Result<UploadedImageInfo>> MoveToLogoAsync(string tempId, CancellationToken cancellationToken = default)
        {
            try
            {
                var metadataFilePath = Path.GetFullPath(Path.Combine(_tempPath, $"{tempId}_metadata.json"));
                var tempImagePath = Path.GetFullPath(Path.Combine(_tempPath, $"{tempId}"));
                var tempThumbnailPath = Path.GetFullPath(Path.Combine(_tempPath, $"{tempId}_thumbnail.jpg"));

                // Check if metadata file exists
                if (!File.Exists(metadataFilePath))
                {
                    return Result<UploadedImageInfo>.Failure("Temporary image metadata not found");
                }

                // Read metadata
                var metadataJson = await File.ReadAllTextAsync(metadataFilePath, cancellationToken);
                var metadata = JsonSerializer.Deserialize<ImageMetadataDto>(metadataJson, JsonConfigurationExtensions.GetUtcDateTimeJsonOptions());

                if (metadata == null)
                {
                    return Result<UploadedImageInfo>.Failure("Invalid metadata format");
                }

                // Check if image has expired
                if (metadata.ExpiresAt < DateTime.UtcNow)
                {
                    return Result<UploadedImageInfo>.Failure("Temporary image has expired");
                }

                // Check if temp file exists
                if (!File.Exists(tempImagePath))
                {
                    return Result<UploadedImageInfo>.Failure("Temporary image file not found");
                }

                // Generate logo filename
                var logoFileName = $"{Guid.NewGuid()}_{metadata.OriginalFileName}";
                var logoPath = Path.Combine(_logoPath, logoFileName);

                // Move logo to logos directory
                File.Move(tempImagePath, logoPath);
                
                // Handle thumbnail if it exists
                string? thumbnailUrl = null;
                if (File.Exists(tempThumbnailPath))
                {
                    var logoThumbnailPath = Path.Combine(_logoPath, $"thumb_{logoFileName}");
                    File.Move(tempThumbnailPath, logoThumbnailPath);
                    thumbnailUrl = $"/uploads/logos/thumb_{logoFileName}";
                }

                // Clean up temp metadata
                File.Delete(metadataFilePath);

                var uploadedInfo = new UploadedImageInfo
                {
                    ImageUrl = $"/uploads/logos/{logoFileName}",
                    ThumbnailUrl = thumbnailUrl,
                    FileName = logoFileName,
                    ContentType = metadata.ContentType,
                    FileSize = metadata.FileSize,
                    Width = metadata.Width,
                    Height = metadata.Height
                };

                _logger.LogInformation("Logo moved to permanent storage: {TempId} -> {FileName}", tempId, logoFileName);

                return Result<UploadedImageInfo>.Success(uploadedInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moving logo to permanent storage: {TempId}", tempId);
                return Result<UploadedImageInfo>.Failure("Failed to move logo to permanent storage");
            }
        }

        public async Task<Result> DeleteLogoAsync(string logoUrl, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(logoUrl))
                    return Result.Success(); // Nothing to delete

                // Extract filename from URL
                var fileName = Path.GetFileName(logoUrl);
                if (string.IsNullOrWhiteSpace(fileName))
                    return Result.Success(); // Invalid URL format

                var logoPath = Path.Combine(_logoPath, fileName);
                var thumbnailPath = Path.Combine(_logoPath, $"thumb_{fileName}");

                // Delete logo file if it exists
                if (File.Exists(logoPath))
                {
                    File.Delete(logoPath);
                    _logger.LogInformation("Deleted logo: {LogoPath}", logoPath);
                }

                // Delete thumbnail if it exists
                if (File.Exists(thumbnailPath))
                {
                    File.Delete(thumbnailPath);
                    _logger.LogInformation("Deleted logo thumbnail: {ThumbnailPath}", thumbnailPath);
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting logo: {LogoUrl}", logoUrl);
                return Result.Failure("Failed to delete logo");
            }
        }

        private static (int? width, int? height) GetImageDimensions(byte[] imageData)
        {
            try
            {
                using var stream = new MemoryStream(imageData);
                using var image = Image.FromStream(stream);
                return (image.Width, image.Height);
            }
            catch
            {
                return (null, null);
            }
        }

        private string GetImageDestinationPath(ImageUploadType uploadType)
        {
            switch (uploadType)
            {
                case ImageUploadType.Temp:
                    return _tempPath;
                case ImageUploadType.AdImaeg:
                    return _permanentPath;
                case ImageUploadType.AdThumnbnail:
                    return _thumbnailPath;  
                case ImageUploadType.Logo:
                    return _logoPath;
                default:
                    return string.Empty;
            }
        }
    }
}