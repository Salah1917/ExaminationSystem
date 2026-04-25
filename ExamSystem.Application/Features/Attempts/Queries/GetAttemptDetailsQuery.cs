using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Attempts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Attempts.Queries;

public class GetAttemptDetailsQuery : IRequest<ApiResponse<AttemptDetailsDto>>
{
    public Guid AttemptId { get; }
    public Guid? UserId { get; }

    public GetAttemptDetailsQuery(Guid attemptId, Guid? userId = null)
    {
        AttemptId = attemptId;
        UserId = userId;
    }
}

public class GetAttemptDetailsQueryHandler : IRequestHandler<GetAttemptDetailsQuery, ApiResponse<AttemptDetailsDto>>
{
    private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;

    public GetAttemptDetailsQueryHandler(IGenericRepository<QuizAttempt, Guid> attemptRepo)
    {
        _attemptRepo = attemptRepo;
    }

    public async Task<ApiResponse<AttemptDetailsDto>> Handle(GetAttemptDetailsQuery request, CancellationToken cancellationToken)
    {
        var query = _attemptRepo.GetQueryable()
            .Where(a => a.Id == request.AttemptId && !a.IsDeleted);

        if (request.UserId.HasValue)
        {
            query = query.Where(a => a.Student.UserId == request.UserId.Value);
        }

        var attempt = await query
            .Select(a => new AttemptDetailsDto
            {
                AttemptId = a.Id,
                StudentId = a.StudentId,
                QuizId = a.QuizId,
                Status = a.Status,
                StartTime = a.StartTime,
                Deadline = a.Deadline,
                SubmittedAt = a.SubmittedAt,
                Score = a.Score,
                Passed = a.Passed,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                Questions = a.AttemptAnswers
                    .Where(aa => !aa.IsDeleted && !aa.Question.IsDeleted)
                    .OrderBy(aa => aa.Question.OrderIndex)
                    .Select(aa => new AttemptQuestionDto
                    {
                        QuestionId = aa.QuestionId,
                        QuestionText = aa.Question.Text,
                        OrderIndex = aa.Question.OrderIndex,
                        SelectedOptionId = aa.SelectedOptionId,
                        SelectedOptionText = aa.SelectedOption == null ? null : aa.SelectedOption.Text,
                        CorrectOptions = aa.Question.Options
                            .Where(o => o.IsCorrect && !o.IsDeleted)
                            .Select(o => new AttemptOptionDto
                            {
                                OptionId = o.Id,
                                Text = o.Text
                            })
                            .ToList(),
                        Score = aa.IsCorrect == null ? null : aa.IsCorrect.Value ? 1m : 0m
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
        {
            return ResponseFactory.Failure<AttemptDetailsDto>(ResponseCodes.NotFound, "Attempt not found.");
        }

        attempt.TotalScore = attempt.Score
            ?? (attempt.Questions?.Sum(q => q.Score ?? 0m) ?? 0m);
        return ResponseFactory.Success(attempt, ResponseCodes.Ok, "Attempt retrieved successfully.");
    }
}
