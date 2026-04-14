using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Quizzes;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Diplomas;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Quizzes.Commands.Create;

public record CreateQuizCommand(CreateQuizDto Dto) : IRequest<ApiResponse<Guid>>;

public class CreateQuizValidator : AbstractValidator<CreateQuizCommand>
{
    public CreateQuizValidator()
    {
        RuleFor(x => x.Dto.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(200);

        RuleFor(x => x.Dto.DurationMinutes)
            .GreaterThan(0);

        RuleFor(x => x.Dto.DiplomaId)
            .NotEmpty();
    }
}
