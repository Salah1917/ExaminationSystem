using System;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Quizzes;
using ExamSystem.Application.Features.Quizzes.Queries;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Quizzes.Commands.PublishQuiz
{
    public record PublishQuizCommand(Guid QuizId) : IRequest<ApiResponse<QuizValidationResultDto>>;

    public class PublishQuizCommandHandler : IRequestHandler<PublishQuizCommand, ApiResponse<QuizValidationResultDto>>
    {
        private readonly IGenericRepository<Quiz, Guid> _quizRepo;
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public PublishQuizCommandHandler(
            IGenericRepository<Quiz, Guid> quizRepo,
            IMediator mediator,
            IUnitOfWork unitOfWork)
        {
            _quizRepo = quizRepo;
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<QuizValidationResultDto>> Handle(
            PublishQuizCommand request,
            CancellationToken cancellationToken)
        {
            var quiz = await _quizRepo.GetQueryable()
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.IsDeleted, cancellationToken);

            if (quiz == null)
            {
                return ResponseFactory.Failure<QuizValidationResultDto>("404", "Quiz not found.");
            }

            if (quiz.Status == QuizStatus.Published)
            {
                return ResponseFactory.Failure<QuizValidationResultDto>("409", "Quiz is already published.");
            }

            // Run pre-publish validation
            var validation = await _mediator.Send(new GetQuizValidationQuery(request.QuizId), cancellationToken);
            if (!validation.Success || validation.Data == null || !validation.Data.IsValid)
            {
                return validation;
            }

            quiz.Status = QuizStatus.Published;
            quiz.PublishedAt = DateTime.UtcNow;
            quiz.UpdatedAt = DateTime.UtcNow;

            await _quizRepo.UpdateAsync(quiz);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ResponseFactory.Success(
                new QuizValidationResultDto { IsValid = true, Checks = new List<QuizValidationCheckDto>() },
                "200",
                "Quiz published successfully.");
        }
    }
}
