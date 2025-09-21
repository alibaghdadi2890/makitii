using Makitii.Domain.Common;

namespace Makitii.Domain.Entities
{
    public class AdImage : BaseEntity
    {
        public Guid AdId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public long FileSize { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsPrimary { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
        public string? AltText { get; set; }

        public virtual Ad Ad { get; set; } = null!;

        public string GetDisplaySize()
        {
            if (Width.HasValue && Height.HasValue)
                return $"{Width}x{Height}";
            return "Unknown";
        }

        public string GetFileSizeFormatted()
        {
            const int unit = 1024;
            if (FileSize < unit) return $"{FileSize} B";
            int exp = (int)(Math.Log(FileSize) / Math.Log(unit));
            return $"{FileSize / Math.Pow(unit, exp):F1} {("KMGTPE"[exp - 1])}B";
        }
    }
}