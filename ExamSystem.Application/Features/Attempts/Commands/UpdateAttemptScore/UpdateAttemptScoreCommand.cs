using System;
using ExamSystem.Application.Common.Responses;
using MediatR;

namespace ExamSystem.Application.Features.Attempts.Commands.UpdateAttemptScore;

public class UpdateAttemptScoreCommand : IRequest<ApiResponse<bool>>
{
    public Guid AttemptId { get; set; }
    public decimal Score { get; set; }
    public bool Passed { get; set; }
}
