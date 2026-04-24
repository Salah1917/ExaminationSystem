using System;

namespace ExamSystem.Application.DTOs.Attempts;

public class SubmittedAttemptDto
{
    public Guid AttemptId { get; set; }
    public Guid StudentId { get; set; }
    public Guid QuizId { get; set; }
    public DateTime SubmittedAt { get; set; }
}
