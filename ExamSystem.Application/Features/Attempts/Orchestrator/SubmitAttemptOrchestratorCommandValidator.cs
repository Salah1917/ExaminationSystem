using FluentValidation;

namespace ExamSystem.Application.Features.Attempts.Orchestrator;

public class SubmitAttemptOrchestratorCommandValidator : AbstractValidator<SubmitAttemptOrchestratorCommand>
{
    public SubmitAttemptOrchestratorCommandValidator()
    {
        RuleFor(x => x.AttemptId)
            .NotEmpty();
    }
}
