using ExamSystem.Domain.Enums;
using System;

namespace ExamSystem.Application.DTOs.Quizzes
{
    /// <summary>
    /// Student-safe quiz read model. Intentionally excludes questions/options and their
    /// IsCorrect flags to prevent answer leakage.
    /// </summary>
    public class QuizDto
    {
        public Guid Id { get; set; }
        public Guid DiplomaId { get; set; }
        public string Title { get; set; } = default!;
        public string? Instructions { get; set; }
        public int DurationMinutes { get; set; }
        public decimal PassScore { get; set; }
        public int? MaxAttempts { get; set; }
        public QuizStatus Status { get; set; }
        public DateTime? PublishedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
