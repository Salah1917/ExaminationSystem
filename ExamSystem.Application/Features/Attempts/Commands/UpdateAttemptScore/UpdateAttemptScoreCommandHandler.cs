using System;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Attempts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Attempts.Commands.UpdateAttemptScore;

public class UpdateAttemptScoreCommandHandler : IRequestHandler<UpdateAttemptScoreCommand, ApiResponse<bool>>
{
    private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;

    public UpdateAttemptScoreCommandHandler(IGenericRepository<QuizAttempt, Guid> attemptRepo)
    {
        _attemptRepo = attemptRepo;
    }

    public async Task<ApiResponse<bool>> Handle(UpdateAttemptScoreCommand request, CancellationToken cancellationToken)
    {
        var attempt = await _attemptRepo.GetQueryable()
            .FirstOrDefaultAsync(a => a.Id == request.AttemptId && !a.IsDeleted, cancellationToken);

        if (attempt is null)
        {
            return ResponseFactory.Failure<bool>(ResponseCodes.NotFound, "Attempt not found.");
        }

        attempt.Score = request.Score;
        attempt.Passed = request.Passed;
        attempt.UpdatedAt = DateTime.UtcNow;

        await _attemptRepo.UpdateAsync(attempt);

        return ResponseFactory.Success(true, ResponseCodes.Ok, "Attempt score updated successfully.");
    }
}
