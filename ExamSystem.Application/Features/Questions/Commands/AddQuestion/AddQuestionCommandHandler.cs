using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Quizzes;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Questions.Commands.AddQuestion
{
    public class AddQuestionCommandHandler : IRequestHandler<AddQuestionCommand, ApiResponse<Guid>>
    {
        private readonly IGenericRepository<Question, Guid> _questionRepo;

        public AddQuestionCommandHandler(IGenericRepository<Question, Guid> questionRepo)
        {
            _questionRepo = questionRepo;
        }

        public async Task<ApiResponse<Guid>> Handle(AddQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = new Question
            {
                Id = Guid.NewGuid(),
                QuizId = request.QuizId,
                Text = request.Dto.Text,
                Explanation = request.Dto.Explanation,
                OrderIndex = request.Dto.OrderIndex,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false,
                Options = request.Dto.Options.Select(o => new Option
                {
                    Id = Guid.NewGuid(),
                    Text = o.Text,
                    IsCorrect = o.IsCorrect,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsDeleted = false
                }).ToList()
            };

            await _questionRepo.AddAsync(question);

            return ResponseFactory.Success(question.Id, "201", "Question successfully added to quiz.");
        }
    }
}
