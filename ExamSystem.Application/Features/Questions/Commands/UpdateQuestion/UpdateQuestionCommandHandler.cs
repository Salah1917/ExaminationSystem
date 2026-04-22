using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Quizzes;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Questions.Commands.UpdateQuestion
{
    public class UpdateQuestionCommandHandler : IRequestHandler<UpdateQuestionCommand, ApiResponse<bool>>
    {
        private readonly IGenericRepository<Question, Guid> _questionRepo;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateQuestionCommandHandler(
            IGenericRepository<Question, Guid> questionRepo,
            IUnitOfWork unitOfWork)
        {
            _questionRepo = questionRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<bool>> Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = await _questionRepo.GetQueryable()
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == request.QuestionId && !q.IsDeleted, cancellationToken);

            if (question == null)
            {
                return ResponseFactory.Failure<bool>("404", "Question not found.");
            }

            question.Text = request.Dto.Text;
            question.Explanation = request.Dto.Explanation;
            question.OrderIndex = request.Dto.OrderIndex;
            question.UpdatedAt = DateTime.UtcNow;

            var incomingOptionIds = request.Dto.Options
                .Where(o => o.Id.HasValue)
                .Select(o => o.Id!.Value)
                .ToList();

            // 1. Delete removed options
            var optionsToRemove = question.Options
                .Where(o => !incomingOptionIds.Contains(o.Id))
                .ToList();

            foreach (var opt in optionsToRemove)
            {
                question.Options.Remove(opt);
            }

            // 2. Update existing and Add new options
            foreach (var incomingOpt in request.Dto.Options)
            {
                if (incomingOpt.Id.HasValue)
                {
                    var existingOpt = question.Options.FirstOrDefault(o => o.Id == incomingOpt.Id.Value);
                    if (existingOpt != null)
                    {
                        existingOpt.Text = incomingOpt.Text;
                        existingOpt.IsCorrect = incomingOpt.IsCorrect;
                        existingOpt.UpdatedAt = DateTime.UtcNow;
                    }
                }
                else
                {
                    question.Options.Add(new Option
                    {
                        Id = Guid.NewGuid(),
                        Text = incomingOpt.Text,
                        IsCorrect = incomingOpt.IsCorrect,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        IsDeleted = false
                    });
                }
            }

            await _questionRepo.UpdateAsync(question);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ResponseFactory.Success(true, "200", "Question updated successfully.");
        }
    }
}
