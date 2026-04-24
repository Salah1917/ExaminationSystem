using System;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using MediatR;

namespace ExamSystem.Application.Features.Attempts.Commands.CalculateAttemptScore;

public class CalculateAttemptScoreCommandHandler : IRequestHandler<CalculateAttemptScoreCommand, ApiResponse<AttemptScoreDto>>
{
    public CalculateAttemptScoreCommandHandler()
    {
    }

    public async Task<ApiResponse<AttemptScoreDto>> Handle(CalculateAttemptScoreCommand request, CancellationToken cancellationToken)
    {
        var score = request.TotalQuestions == 0
            ? 0m
            : Math.Round((request.CorrectAnswers * 100m) / request.TotalQuestions, 2, MidpointRounding.AwayFromZero);

        var passed = score >= request.QuizPassScore;

        return await Task.FromResult(ResponseFactory.Success(new AttemptScoreDto
        {
            Score = score,
            Passed = passed
        }, ResponseCodes.Ok, "Attempt score calculated successfully."));
    }
}
