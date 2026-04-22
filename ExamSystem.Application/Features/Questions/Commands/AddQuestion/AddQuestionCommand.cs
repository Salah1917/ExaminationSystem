using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Questions;
using MediatR;
using System;

namespace ExamSystem.Application.Features.Questions.Commands.AddQuestion
{
    public class AddQuestionCommand : IRequest<ApiResponse<Guid>>
    {
        public Guid QuizId { get; set; }
        public CreateQuestionDto Dto { get; set; } = default!;
    }
}
