using ExamSystem.Application.Features.Diplomas.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers;

[Route("api/diplomas")]
[ApiController]
[Authorize]
public class UserDiplomasController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserDiplomasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GetDiplomasQuery query, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(query, cancellationToken);
        return Ok(response);
    }
}
