using System;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Markers;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using ExamSystem.Application.Features.Attempts.Commands.CalculateAttemptScore;
using ExamSystem.Application.Features.Attempts.Commands.CreateAttemptResult;
using ExamSystem.Application.Features.Attempts.Commands.SubmitAttempt;
using ExamSystem.Application.Features.Attempts.Commands.UpdateAttemptScore;
using ExamSystem.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Attempts.Orchestrator;

public class SubmitAttemptOrchestratorCommand : IRequest<ApiResponse<SubmitAttemptResultDto>>, ITransactionalRequest
{
    public Guid AttemptId { get; set; }
    public Guid UserId { get; set; }
}

public class SubmitAttemptOrchestrator : IRequestHandler<SubmitAttemptOrchestratorCommand, ApiResponse<SubmitAttemptResultDto>>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitAttemptOrchestrator(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<SubmitAttemptResultDto>> Handle(SubmitAttemptOrchestratorCommand request, CancellationToken cancellationToken)
    {
        var submitResult = await _mediator.Send(new SubmitAttemptCommand(request.AttemptId, request.UserId), cancellationToken);
        if (!submitResult.Success || submitResult.Data is null)
        {
            return ResponseFactory.Failure<SubmitAttemptResultDto>(submitResult.Code, submitResult.Message, submitResult.Errors);
        }

        var scoreResult = await _mediator.Send(new CalculateAttemptScoreCommand(
            submitResult.Data.TotalQuestions,
            submitResult.Data.CorrectAnswers,
            submitResult.Data.QuizPassScore), cancellationToken);

        if (!scoreResult.Success || scoreResult.Data is null)
        {
            return ResponseFactory.Failure<SubmitAttemptResultDto>(scoreResult.Code, scoreResult.Message, scoreResult.Errors);
        }

        var updateScoreResult = await _mediator.Send(new UpdateAttemptScoreCommand
        {
            AttemptId = submitResult.Data.AttemptId,
            Score = scoreResult.Data.Score,
            Passed = scoreResult.Data.Passed
        }, cancellationToken);

        if (!updateScoreResult.Success)
        {
            return ResponseFactory.Failure<SubmitAttemptResultDto>(updateScoreResult.Code, updateScoreResult.Message, updateScoreResult.Errors);
        }

        var createResult = await _mediator.Send(new CreateAttemptResultCommand
        {
            AttemptId = submitResult.Data.AttemptId,
            StudentId = submitResult.Data.StudentId,
            QuizId = submitResult.Data.QuizId,
            SubmittedAt = submitResult.Data.SubmittedAt,
            Score = scoreResult.Data.Score,
            Passed = scoreResult.Data.Passed
        }, cancellationToken);

        if (!createResult.Success)
        {
            return ResponseFactory.Failure<SubmitAttemptResultDto>(createResult.Code, createResult.Message, createResult.Errors);
        }

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_AttemptResults_AttemptId", StringComparison.OrdinalIgnoreCase) == true)
        {
            return ResponseFactory.Failure<SubmitAttemptResultDto>(ResponseCodes.Conflict, "Attempt result already exists.");
        }

        return ResponseFactory.Success(new SubmitAttemptResultDto
        {
            AttemptId = submitResult.Data.AttemptId,
            StudentId = submitResult.Data.StudentId,
            QuizId = submitResult.Data.QuizId,
            SubmittedAt = submitResult.Data.SubmittedAt,
            Score = scoreResult.Data.Score,
            Passed = scoreResult.Data.Passed
        }, ResponseCodes.Ok, "Attempt submitted successfully.");
    }
}
