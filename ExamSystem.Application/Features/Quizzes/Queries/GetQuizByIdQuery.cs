using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Quizzes;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Quizzes.Queries
{
    public class GetQuizByIdQuery : IRequest<ApiResponse<Quiz>>
    {
        public Guid QuizId { get; set; }

        public GetQuizByIdQuery(Guid quizId)
        {
            QuizId = quizId;
        }
    }

    public class GetQuizByIdQueryHandler : IRequestHandler<GetQuizByIdQuery, ApiResponse<Quiz>>
    {
        private readonly IGenericRepository<Quiz, Guid> _quizRepo;

        public GetQuizByIdQueryHandler(IGenericRepository<Quiz, Guid> quizRepo)
        {
            _quizRepo = quizRepo;
        }

        public async Task<ApiResponse<Quiz>> Handle(GetQuizByIdQuery request, CancellationToken cancellationToken)
        {
            var quiz = await _quizRepo.GetQueryable()
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.IsDeleted, cancellationToken);

            if (quiz is null)
            {
                return ResponseFactory.Failure<Quiz>("404", "Quiz not found.");
            }

            return ResponseFactory.Success(quiz, "200", "Quiz retrieved successfully.");
        }
    }
}
