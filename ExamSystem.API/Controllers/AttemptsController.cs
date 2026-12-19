using System;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Features.Attempts.Orchestrator;
using ExamSystem.Application.Features.Attempts.Queries;
using ExamSystem.Application.Interfaces.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers;

[Route("api/attempts")]
[ApiController]
[Authorize]
public class AttemptsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUserContext _userContext;

    public AttemptsController(IMediator mediator, IUserContext userContext)
    {
        _mediator = mediator;
        _userContext = userContext;
    }

    [HttpPost("{id:guid}/submit")]
    public async Task<IActionResult> Submit([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new SubmitAttemptOrchestratorCommand
        {
            AttemptId = id,
            UserId = _userContext.UserId
        });

        if (result.Code == ResponseCodes.NotFound)
        {
            return NotFound(result);
        }

        if (result.Code == ResponseCodes.Conflict)
        {
            return Conflict(result);
        }

        if (result.Code == ResponseCodes.ValidationFailed)
        {
            return UnprocessableEntity(result);
        }

        return Ok(result);
    }

    [HttpGet("{id:guid}/timer")]
    public async Task<IActionResult> Timer([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new GetAttemptTimerQuery(id, _userContext.UserId));

        if (result.Code == ResponseCodes.NotFound)
        {
            return NotFound(result);
        }

        return Ok(new { seconds_remaining = result.Data });
    }
}
