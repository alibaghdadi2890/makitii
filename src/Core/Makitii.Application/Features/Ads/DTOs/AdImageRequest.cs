using Microsoft.AspNetCore.Http;

namespace Makitii.Application.Features.Ads.DTOs
{
    public class AdImageRequest
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public byte[] ImageData { get; set; } = Array.Empty<byte>();
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
        public string? AltText { get; set; }
    }

    public class AdImageUploadRequest
    {
        public IFormFile File { get; set; } = null!;
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
        public string? AltText { get; set; }
    }
}