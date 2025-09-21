using Makitii.Domain.Common;
using Makitii.Domain.Enums;

namespace Makitii.Domain.Entities
{
    public class AnonymousSession : BaseEntity
    {
        public string SessionToken { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public DateTime LastActivityAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
        
        public virtual ICollection<AnonymousActivity> Activities { get; set; } = new List<AnonymousActivity>();
        public virtual ICollection<AnonymousInterest> Interests { get; set; } = new List<AnonymousInterest>();
    }
}