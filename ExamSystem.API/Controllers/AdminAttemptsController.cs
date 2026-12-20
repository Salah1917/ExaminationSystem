using System;
using System.Threading.Tasks;
using ExamSystem.API.ViewModels.Attempts;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Features.Attempts.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers;

[Route("api/admin/attempts")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminAttemptsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminAttemptsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAdminAttemptsVM request)
    {
        var query = new GetAdminAttemptsQuery
        {
            Page = request.Page ?? 1,
            PageSize = request.PerPage ?? 20,
            QuizId = request.QuizId,
            StudentId = request.StudentId,
            SortBy = request.SortBy,
            SortDir = request.SortDir
        };

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new GetAttemptDetailsQuery(id));

        if (result.Code == ResponseCodes.NotFound)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}
