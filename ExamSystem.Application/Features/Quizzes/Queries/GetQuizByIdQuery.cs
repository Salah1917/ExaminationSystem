using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Quizzes;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Quizzes;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Quizzes.Queries
{
    public class GetQuizByIdQuery : IRequest<ApiResponse<QuizDto>>
    {
        public Guid QuizId { get; set; }

        public GetQuizByIdQuery(Guid quizId)
        {
            QuizId = quizId;
        }
    }

    public class GetQuizByIdQueryHandler : IRequestHandler<GetQuizByIdQuery, ApiResponse<QuizDto>>
    {
        private readonly IGenericRepository<Quiz, Guid> _quizRepo;

        public GetQuizByIdQueryHandler(IGenericRepository<Quiz, Guid> quizRepo)
        {
            _quizRepo = quizRepo;
        }

        public async Task<ApiResponse<QuizDto>> Handle(GetQuizByIdQuery request, CancellationToken cancellationToken)
        {
            var quiz = await _quizRepo.GetQueryable()
                .Where(q => q.Id == request.QuizId && !q.IsDeleted)
                .Select(q => new QuizDto
                {
                    Id = q.Id,
                    DiplomaId = q.DiplomaId,
                    Title = q.Title,
                    Instructions = q.Instructions,
                    DurationMinutes = q.DurationMinutes,
                    PassScore = q.PassScore,
                    MaxAttempts = q.MaxAttempts,
                    Status = q.Status,
                    PublishedAt = q.PublishedAt,
                    CreatedAt = q.CreatedAt,
                    UpdatedAt = q.UpdatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (quiz is null)
            {
                return ResponseFactory.Failure<QuizDto>("404", "Quiz not found.");
            }

            // Questions/options (and their IsCorrect flags) are intentionally excluded to prevent answer leakage.
            return ResponseFactory.Success(quiz, "200", "Quiz retrieved successfully.");
        }
    }
}
