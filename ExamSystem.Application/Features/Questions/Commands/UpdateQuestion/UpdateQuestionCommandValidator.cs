using FluentValidation;
using System.Linq;

namespace ExamSystem.Application.Features.Questions.Commands.UpdateQuestion
{
    public class UpdateQuestionCommandValidator : AbstractValidator<UpdateQuestionCommand>
    {
        public UpdateQuestionCommandValidator()
        {
            RuleFor(x => x.QuestionId).NotEmpty().WithMessage("Question ID is required.");

            RuleFor(x => x.Dto).NotNull()
                .DependentRules(() =>
                {
                    RuleFor(x => x.Dto.Text)
                        .NotEmpty().WithMessage("Question text is required.");

                    RuleFor(x => x.Dto.Options)
                        .NotNull()
                        .Must(options => options != null && options.Count >= 2)
                        .WithMessage("A question must have at least 2 options.");

                    RuleFor(x => x.Dto.Options)
                        .Must(options => options != null && options.Count(o => o.IsCorrect) == 1)
                        .WithMessage("A question must have exactly one correct option.");
                });
        }
    }
}
