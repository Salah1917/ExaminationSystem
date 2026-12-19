using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Quizzes.Commands.UnpublishQuiz
{
    public record UnpublishQuizCommand(Guid QuizId) : IRequest<ApiResponse<bool>>;

    public class UnpublishQuizCommandHandler : IRequestHandler<UnpublishQuizCommand, ApiResponse<bool>>
    {
        private readonly IGenericRepository<Quiz, Guid> _quizRepo;
        private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;
        private readonly IUnitOfWork _unitOfWork;

        public UnpublishQuizCommandHandler(
            IGenericRepository<Quiz, Guid> quizRepo,
            IGenericRepository<QuizAttempt, Guid> attemptRepo,
            IUnitOfWork unitOfWork)
        {
            _quizRepo = quizRepo;
            _attemptRepo = attemptRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<bool>> Handle(
            UnpublishQuizCommand request,
            CancellationToken cancellationToken)
        {
            var quiz = await _quizRepo.GetQueryable()
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.IsDeleted, cancellationToken);

            if (quiz == null)
            {
                return ResponseFactory.Failure<bool>("404", "Quiz not found.");
            }

            if (quiz.Status != QuizStatus.Published)
            {
                return ResponseFactory.Failure<bool>("409", "Quiz is not published.");
            }

            // Block unpublish if any attempt is still in progress
            var inProgressExists = await _attemptRepo.GetQueryable()
                .AnyAsync(a =>
                    a.QuizId == request.QuizId &&
                    a.Status == AttemptStatus.InProgress &&
                    !a.IsDeleted, cancellationToken);

            if (inProgressExists)
            {
                return ResponseFactory.Failure<bool>("409", "Cannot unpublish: one or more attempts are in progress.");
            }

            quiz.Status = QuizStatus.Draft;
            quiz.PublishedAt = null;
            quiz.UpdatedAt = DateTime.UtcNow;

            await _quizRepo.UpdateAsync(quiz);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ResponseFactory.Success(true, "200", "Quiz unpublished successfully.");
        }
    }
}
