using ExamSystem.Application.DTOs.Questions;
using ExamSystem.Application.Features.Questions.Commands.DeleteQuestion;
using ExamSystem.Application.Features.Questions.Commands.UpdateQuestion;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ExamSystem.API.Controllers;

[Route("api/admin/questions")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminQuestionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminQuestionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPut("{questionId}")]
    public async Task<IActionResult> UpdateQuestion([FromRoute] Guid questionId, [FromBody] UpdateQuestionDto request)
    {
        var command = new UpdateQuestionCommand
        {
            QuestionId = questionId,
            Dto = request
        };

        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [HttpDelete("{questionId}")]
    public async Task<IActionResult> DeleteQuestion([FromRoute] Guid questionId)
    {
        var command = new DeleteQuestionCommand
        {
            QuestionId = questionId
        };

        var result = await _mediator.Send(command);

        return Ok(result);
    }
}
