using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Questions.Commands.DeleteQuestion
{
    public class DeleteQuestionCommandHandler : IRequestHandler<DeleteQuestionCommand, ApiResponse<bool>>
    {
        private readonly IGenericRepository<Question, Guid> _questionRepo;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteQuestionCommandHandler(
            IGenericRepository<Question, Guid> questionRepo,
            IUnitOfWork unitOfWork)
        {
            _questionRepo = questionRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<bool>> Handle(DeleteQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = await _questionRepo.GetQueryable()
                .Include(q => q.Quiz)
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == request.QuestionId && !q.IsDeleted, cancellationToken);

            if (question == null)
            {
                return ResponseFactory.Failure<bool>("404", "Question not found.");
            }

            if (question.Quiz.Status == QuizStatus.Published)
            {
                return ResponseFactory.Failure<bool>("409", "Cannot delete a question from a published quiz. Please unpublish the quiz first.");
            }

            // Instead of soft-deleting, the repository might just use DeleteAsync.
            // But looking at the entity `IsDeleted = true` pattern, we update it if soft deleting.
            question.IsDeleted = true;
            question.DeletedAt = DateTime.UtcNow;

            foreach (var opt in question.Options)
            {
                opt.IsDeleted = true;
                // Note: Optional to set UpdatedAt if entity tracks it consistently
                opt.UpdatedAt = DateTime.UtcNow;
            }

            await _questionRepo.UpdateAsync(question);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ResponseFactory.Success(true, "200", "Question deleted successfully.");
        }
    }
}
