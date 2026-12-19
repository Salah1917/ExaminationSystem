using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using FluentValidation;
using MediatR;

namespace ExamSystem.Application.Features.Attempts.Commands.StartQuiz
{
    public record StartQuizCommand(Guid QuizId, Guid UserId) : IRequest<ApiResponse<StartQuizResponseDto>>;

    public class StartQuizCommandValidator : AbstractValidator<StartQuizCommand>
    {
        public StartQuizCommandValidator()
        {
            RuleFor(x => x.QuizId).NotEmpty();
            RuleFor(x => x.UserId).NotEmpty();
        }
    }
}
