using System;

namespace ExamSystem.Application.DTOs.Quizzes
{
    public class CreateQuizDto
    {
        public Guid DiplomaId { get; set; }
        public string Title { get; set; } = default!;
        public int DurationMinutes { get; set; }
        public decimal? PassScore { get; set; }
        public int? MaxAttempts { get; set; }
    }
}
