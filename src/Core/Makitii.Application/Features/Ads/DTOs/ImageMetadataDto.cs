namespace Makitii.Application.Features.Ads.DTOs
{
    public class ImageMetadataDto
    {
        public string TempId { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string TempFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
        public string TempImageUrl { get; set; } = string.Empty;
        public string TempThumbnailUrl { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }

    public class AdImageMetadataRequest
    {
        public string TempId { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
        public string? AltText { get; set; }
    }
}