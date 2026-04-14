using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Quizzes;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Quizzes;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Quizzes.Commands.Update;

public record UpdateQuizCommand(UpdateQuizDto UpdateQuizDto) : IRequest<ApiResponse<bool>>;

public class UpdateQuizValidator : AbstractValidator<UpdateQuizCommand>
{
    public UpdateQuizValidator()
    {
        RuleFor(x => x.UpdateQuizDto.Title)
            .NotEmpty()
            .MinimumLength(3);

        RuleFor(x => x.UpdateQuizDto.Duration)
            .GreaterThan(0);

        RuleFor(x => x.UpdateQuizDto.PassScore)
            .InclusiveBetween(0, 100)
            .When(x => x.UpdateQuizDto.PassScore.HasValue);
    }
}