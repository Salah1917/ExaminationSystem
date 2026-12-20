using System;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Attempts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Attempts.Queries;

public record GetAttemptTimerQuery(Guid AttemptId, Guid UserId) : IRequest<ApiResponse<int>>;

public class GetAttemptTimerQueryHandler : IRequestHandler<GetAttemptTimerQuery, ApiResponse<int>>
{
    private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;

    public GetAttemptTimerQueryHandler(IGenericRepository<QuizAttempt, Guid> attemptRepo)
    {
        _attemptRepo = attemptRepo;
    }

    public async Task<ApiResponse<int>> Handle(GetAttemptTimerQuery request, CancellationToken cancellationToken)
    {
        var deadline = await _attemptRepo.GetQueryable()
            .AsNoTracking()
            .Where(a => a.Id == request.AttemptId && !a.IsDeleted && a.Student.UserId == request.UserId)
            .Select(a => (DateTime?)a.Deadline)
            .FirstOrDefaultAsync(cancellationToken);

        if (!deadline.HasValue)
        {
            return ResponseFactory.Failure<int>(ResponseCodes.NotFound, "Attempt not found.");
        }

        var remaining = deadline.Value - DateTime.UtcNow;
        var secondsRemaining = remaining.TotalSeconds <= 0
            ? 0
            : (int)Math.Ceiling(remaining.TotalSeconds);

        return ResponseFactory.Success(secondsRemaining, ResponseCodes.Ok, "Attempt timer retrieved successfully.");
    }
}
