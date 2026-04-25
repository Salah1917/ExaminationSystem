using System;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Features.Attempts.Orchestrator;
using ExamSystem.Application.Features.Attempts.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers;

[Route("api/attempts")]
[ApiController]
public class AttemptsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AttemptsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{id:guid}/submit")]
    public async Task<IActionResult> Submit([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new SubmitAttemptOrchestratorCommand
        {
            AttemptId = id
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
        var result = await _mediator.Send(new GetAttemptTimerQuery(id));

        if (result.Code == ResponseCodes.NotFound)
        {
            return NotFound(result);
        }

        return Ok(new { seconds_remaining = result.Data });
    }
}
