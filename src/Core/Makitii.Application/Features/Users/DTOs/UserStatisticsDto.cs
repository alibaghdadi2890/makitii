namespace Makitii.Application.Features.Users.DTOs
{
    public class UserStatisticsDto
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
        public int DeletedUsers { get; set; }
        public int UsersRegisteredToday { get; set; }
        public int UsersRegisteredThisWeek { get; set; }
        public int UsersRegisteredThisMonth { get; set; }
        public int UsersWithAds { get; set; }
        public int UsersWithoutAds { get; set; }
        public Dictionary<string, int> UsersByCountry { get; set; } = new Dictionary<string, int>();
    }
}