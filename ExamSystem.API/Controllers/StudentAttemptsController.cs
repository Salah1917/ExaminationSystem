using System;
using System.Threading.Tasks;
using ExamSystem.API.ViewModels.Attempts;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Features.Attempts.Queries;
using ExamSystem.Application.Interfaces.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers;

[Route("api/student/attempts")]
[ApiController]
[Authorize]
public class StudentAttemptsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUserContext _userContext;

    public StudentAttemptsController(IMediator mediator, IUserContext userContext)
    {
        _mediator = mediator;
        _userContext = userContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetStudentAttemptsVM request)
    {
        var query = new GetStudentAttemptsQuery
        {
            UserId = _userContext.UserId,
            Page = request.Page ?? 1,
            PageSize = request.PageSize ?? 20,
            QuizId = request.QuizId,
            DiplomaId = request.DiplomaId
        };

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new GetAttemptDetailsQuery(id, _userContext.UserId));

        if (result.Code == ResponseCodes.NotFound)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}
