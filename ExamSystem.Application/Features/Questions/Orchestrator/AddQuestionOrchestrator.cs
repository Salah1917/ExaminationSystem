using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Questions;
using ExamSystem.Application.Features.Questions.Commands.AddQuestion;
using ExamSystem.Application.Features.Quizzes.Queries;
using ExamSystem.Application.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Questions.Orchestrator
{
    public class AddQuestionOrchestratorCommand : IRequest<ApiResponse<Guid>>
    {
        public Guid QuizId { get; set; }
        public CreateQuestionDto Dto { get; set; } = default!;
    }

    public class AddQuestionOrchestrator : IRequestHandler<AddQuestionOrchestratorCommand, ApiResponse<Guid>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public AddQuestionOrchestrator(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<Guid>> Handle(AddQuestionOrchestratorCommand request, CancellationToken cancellationToken)
        {
            // Step 1: Verify quiz exists
            var quizResult = await _mediator.Send(new GetQuizByIdQuery(request.QuizId), cancellationToken);

            if (!quizResult.Success)
            {
                return ResponseFactory.Failure<Guid>(quizResult.Code, quizResult.Message);
            }

            // Step 2: Add the question
            var addCommand = new AddQuestionCommand
            {
                QuizId = request.QuizId,
                Dto = request.Dto
            };

            var result = await _mediator.Send(addCommand, cancellationToken);

            // Step 3: Persist changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
