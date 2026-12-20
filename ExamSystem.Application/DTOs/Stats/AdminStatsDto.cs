namespace ExamSystem.Application.DTOs.Stats
{
    public class AdminStatsDto
    {
        public int TotalUsers { get; set; }
        public int ActiveUsersToday { get; set; }
        public int TotalQuizzes { get; set; }
        public int TotalAttempts { get; set; }
        public decimal AvgPassRate { get; set; }
    }
}
