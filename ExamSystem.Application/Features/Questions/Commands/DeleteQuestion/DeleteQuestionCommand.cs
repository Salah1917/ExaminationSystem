using ExamSystem.Application.Common.Responses;
using MediatR;
using System;

namespace ExamSystem.Application.Features.Questions.Commands.DeleteQuestion
{
    public class DeleteQuestionCommand : IRequest<ApiResponse<bool>>
    {
        public Guid QuestionId { get; set; }
    }
}
