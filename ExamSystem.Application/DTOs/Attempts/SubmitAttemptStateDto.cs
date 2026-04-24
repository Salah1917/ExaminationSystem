using System;

namespace ExamSystem.Application.DTOs.Attempts;

public class SubmitAttemptStateDto
{
    public Guid AttemptId { get; set; }
    public Guid StudentId { get; set; }
    public Guid QuizId { get; set; }
    public DateTime SubmittedAt { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public decimal QuizPassScore { get; set; }
}
