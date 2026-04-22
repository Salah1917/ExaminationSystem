using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Questions.Orchestrator
{
    public class AddQuestionOrchestratorCommandValidator : AbstractValidator<AddQuestionOrchestratorCommand>
    {
        public AddQuestionOrchestratorCommandValidator()
        {
            RuleFor(x => x.QuizId)
                .NotEmpty().WithMessage("Quiz ID is required.");

            RuleFor(x => x.Dto).NotNull()
                .DependentRules(() =>
                {
                    RuleFor(x => x.Dto.Text)
                        .NotEmpty().WithMessage("Question text is required.");

                    RuleFor(x => x.Dto.Options)
                        .Cascade(CascadeMode.Stop)
                        .NotNull()
                        .Must(o => o.Count >= 2)
                        .WithMessage("A question must have at least 2 options.")
                        .Must(o => o.Count(x => x.IsCorrect) == 1)
                        .WithMessage("A question must have exactly one correct option.");
                });
        }
    }
}
