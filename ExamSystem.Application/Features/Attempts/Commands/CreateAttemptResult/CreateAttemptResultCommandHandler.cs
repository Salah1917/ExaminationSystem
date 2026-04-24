using System;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Attempts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Attempts.Commands.CreateAttemptResult;

public class CreateAttemptResultCommandHandler : IRequestHandler<CreateAttemptResultCommand, ApiResponse<bool>>
{
    private readonly IGenericRepository<AttemptResult, Guid> _resultRepo;

    public CreateAttemptResultCommandHandler(IGenericRepository<AttemptResult, Guid> resultRepo)
    {
        _resultRepo = resultRepo;
    }

    public async Task<ApiResponse<bool>> Handle(CreateAttemptResultCommand request, CancellationToken cancellationToken)
    {
        var alreadyExists = await _resultRepo.GetQueryable()
            .AnyAsync(r => r.AttemptId == request.AttemptId && !r.IsDeleted, cancellationToken);

        if (alreadyExists)
        {
            return ResponseFactory.Failure<bool>(ResponseCodes.Conflict, "Attempt result already exists.");
        }

        var entity = new AttemptResult
        {
            Id = Guid.NewGuid(),
            AttemptId = request.AttemptId,
            StudentId = request.StudentId,
            QuizId = request.QuizId,
            Score = request.Score,
            Passed = request.Passed,
            SubmittedAt = request.SubmittedAt,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        await _resultRepo.AddAsync(entity);

        return ResponseFactory.Success(true, ResponseCodes.Created, "Attempt result created successfully.");
    }
}
