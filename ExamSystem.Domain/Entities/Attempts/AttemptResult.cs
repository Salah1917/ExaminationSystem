using System;

namespace ExamSystem.Domain.Entities.Attempts;

public class AttemptResult
{
    public Guid Id { get; set; }
    public Guid AttemptId { get; set; }
    public Guid StudentId { get; set; }
    public Guid QuizId { get; set; }
    public decimal Score { get; set; }
    public bool Passed { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; } = false;

    public QuizAttempt Attempt { get; set; } = default!;
}
