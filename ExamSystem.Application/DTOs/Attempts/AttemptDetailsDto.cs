using System;
using System.Collections.Generic;
using ExamSystem.Domain.Enums;

namespace ExamSystem.Application.DTOs.Attempts;

public class AttemptDetailsDto
{
    public Guid AttemptId { get; set; }
    public Guid StudentId { get; set; }
    public Guid QuizId { get; set; }
    public AttemptStatus Status { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public decimal? Score { get; set; }
    public bool? Passed { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public decimal TotalScore { get; set; }
    public List<AttemptQuestionDto> Questions { get; set; } = new();
}

public class AttemptQuestionDto
{
    public Guid QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public Guid? SelectedOptionId { get; set; }
    public string? SelectedOptionText { get; set; }
    public List<AttemptOptionDto> CorrectOptions { get; set; } = new();
    public decimal? Score { get; set; }
}

public class AttemptOptionDto
{
    public Guid OptionId { get; set; }
    public string Text { get; set; } = string.Empty;
}
