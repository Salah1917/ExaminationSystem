using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Attempts.Commands.SubmitAttempt;

public class SubmitAttemptCommandHandler : IRequestHandler<SubmitAttemptCommand, ApiResponse<SubmitAttemptStateDto>>
{
    private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;

    public SubmitAttemptCommandHandler(
        IGenericRepository<QuizAttempt, Guid> attemptRepo)
    {
        _attemptRepo = attemptRepo;
    }

    public async Task<ApiResponse<SubmitAttemptStateDto>> Handle(SubmitAttemptCommand request, CancellationToken cancellationToken)
    {
        var attempt = await _attemptRepo.GetQueryable()
            .Include(a => a.AttemptAnswers)
            .Include(a => a.Quiz)
            .FirstOrDefaultAsync(a => a.Id == request.AttemptId && !a.IsDeleted, cancellationToken);

        if (attempt is null)
        {
            return ResponseFactory.Failure<SubmitAttemptStateDto>(ResponseCodes.NotFound, "Attempt not found.");
        }

        // Ownership enforcement: a student can only submit their own attempt.
        // Returning NotFound (not 403) for a foreign attempt avoids confirming that the attempt exists.
        if (attempt.StudentId != request.UserId)
        {
            return ResponseFactory.Failure<SubmitAttemptStateDto>(ResponseCodes.NotFound, "Attempt not found.");
        }

        if (attempt.Quiz is null || attempt.Quiz.IsDeleted)
        {
            return ResponseFactory.Failure<SubmitAttemptStateDto>(ResponseCodes.NotFound, "Quiz not found.");
        }

        if (attempt.Status == AttemptStatus.Submitted ||
            attempt.Status == AttemptStatus.Completed)
        {
            return ResponseFactory.Failure<SubmitAttemptStateDto>(ResponseCodes.Conflict, "Attempt already submitted or completed.");
        }

        // If deadline has passed, the attempt is auto-submitted using recorded answers.
        var now = DateTime.UtcNow;
        var isTimedOut = now > attempt.Deadline;

        attempt.Status = AttemptStatus.Submitted;
        attempt.SubmittedAt = now;
        attempt.UpdatedAt = now;

        var totalQuestions = attempt.AttemptAnswers.Count(a => !a.IsDeleted);
        var correctAnswers = attempt.AttemptAnswers.Count(a => !a.IsDeleted && a.IsCorrect == true);

        await _attemptRepo.UpdateAsync(attempt);

        var dto = new SubmitAttemptStateDto
        {
            AttemptId = attempt.Id,
            StudentId = attempt.StudentId,
            QuizId = attempt.QuizId,
            SubmittedAt = now,
            TotalQuestions = totalQuestions,
            CorrectAnswers = correctAnswers,
            QuizPassScore = attempt.Quiz.PassScore
        };

        var message = isTimedOut
            ? "Attempt auto-submitted after deadline."
            : "Attempt submitted successfully.";

        return ResponseFactory.Success(dto, ResponseCodes.Ok, message);
    }
}
