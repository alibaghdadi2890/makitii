namespace Makitii.Application.Common.Configuration
{
    public class ImageUploadSettings
    {
        public const string SectionName = "ImageUpload";

        public string TempPath { get; set; } = "wwwroot/uploads/temp";
        public string PermanentPath { get; set; } = "wwwroot/uploads/images";
        public string ThumbnailPath { get; set; } = "wwwroot/uploads/thumbnails";
        public string LogoPath { get; set; } = "wwwroot/uploads/logos";
        public string BaseUrl { get; set; } = "";
        public int ThumbnailWidth { get; set; } = 300;
        public int ThumbnailHeight { get; set; } = 300;
        public int TempFileExpiryHours { get; set; } = 24;
        public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024; // 5MB
        public string[] AllowedContentTypes { get; set; } = { "image/jpeg", "image/jpg", "image/png", "image/webp" };
    }
}