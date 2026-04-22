using System;
using ExamSystem.Domain.Enums;

namespace ExamSystem.Application.DTOs.Attempts;

public class AttemptListItemDto
{
    public Guid AttemptId { get; set; }
    public Guid StudentId { get; set; }
    public Guid QuizId { get; set; }
    public decimal? Score { get; set; }
    public AttemptStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
