using ExamSystem.Application.Features.Attempts.Commands.SubmitAttempt;
using FluentValidation;

namespace ExamSystem.Application.Features.Attempts.Commands.SubmitAttempt;

public class SubmitAttemptCommandValidator : AbstractValidator<SubmitAttemptCommand>
{
    public SubmitAttemptCommandValidator()
    {
        RuleFor(x => x.AttemptId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
