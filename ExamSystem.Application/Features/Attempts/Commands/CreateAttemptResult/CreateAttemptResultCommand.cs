using System;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using MediatR;

namespace ExamSystem.Application.Features.Attempts.Commands.CreateAttemptResult;

public class CreateAttemptResultCommand : IRequest<ApiResponse<bool>>
{
    public Guid AttemptId { get; set; }
    public Guid StudentId { get; set; }
    public Guid QuizId { get; set; }
    public decimal Score { get; set; }
    public bool Passed { get; set; }
    public DateTime SubmittedAt { get; set; }
}
