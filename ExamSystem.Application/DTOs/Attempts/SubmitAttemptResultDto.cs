using System;

namespace ExamSystem.Application.DTOs.Attempts;

public class SubmitAttemptResultDto
{
    public Guid AttemptId { get; set; }
    public Guid StudentId { get; set; }
    public Guid QuizId { get; set; }
    public decimal Score { get; set; }
    public bool Passed { get; set; }
    public DateTime SubmittedAt { get; set; }
}
