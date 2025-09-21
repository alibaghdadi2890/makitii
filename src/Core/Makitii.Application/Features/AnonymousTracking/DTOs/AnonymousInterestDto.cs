namespace Makitii.Application.Features.AnonymousTracking.DTOs
{
    public class AnonymousInterestDto
    {
        public Guid Id { get; set; }
        public Guid AnonymousSessionId { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int InteractionCount { get; set; }
        public decimal InterestScore { get; set; }
        public DateTime LastInteractionAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UpdateInterestRequest
    {
        public string SessionToken { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public decimal ScoreIncrement { get; set; } = 1.0m;
    }

    public class UserInterestProfileDto
    {
        public string SessionToken { get; set; } = string.Empty;
        public List<AnonymousInterestDto> Interests { get; set; } = new();
        public List<string> TopCategoryNames { get; set; } = new();
        public decimal TotalInterestScore { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}