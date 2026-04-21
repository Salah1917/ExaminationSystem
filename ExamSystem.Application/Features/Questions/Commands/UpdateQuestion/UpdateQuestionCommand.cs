using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Questions;
using MediatR;
using System;

namespace ExamSystem.Application.Features.Questions.Commands.UpdateQuestion
{
    public class UpdateQuestionCommand : IRequest<ApiResponse<bool>>
    {
        public Guid QuestionId { get; set; }
        public UpdateQuestionDto Dto { get; set; } = default!;
    }
}
