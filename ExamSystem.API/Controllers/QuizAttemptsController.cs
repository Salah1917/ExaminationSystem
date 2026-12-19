using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Features.Attempts.Commands.StartQuiz;
using ExamSystem.Application.Interfaces.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ExamSystem.API.Controllers;

[Route("api/quizzes")]
[ApiController]
[Authorize]
public class QuizAttemptsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUserContext _userContext;

    public QuizAttemptsController(IMediator mediator, IUserContext userContext)
    {
        _mediator = mediator;
        _userContext = userContext;
    }

    [HttpPost("{quizId:guid}/start")]
    public async Task<IActionResult> Start([FromRoute] Guid quizId)
    {
        var result = await _mediator.Send(new StartQuizCommand(quizId, _userContext.UserId));

        return result.Code switch
        {
            ResponseCodes.Created => StatusCode(StatusCodes.Status201Created, result),
            ResponseCodes.NotFound => NotFound(result),
            ResponseCodes.Conflict => Conflict(result),
            "403" => StatusCode(StatusCodes.Status403Forbidden, result),
            _ => BadRequest(result)
        };
    }
}
