using ExamSystem.API.ViewModels.Quizzes;
using ExamSystem.Application.DTOs.Questions;
using ExamSystem.Application.DTOs.Quizzes;
using ExamSystem.Application.Features.Questions.Orchestrator;
using ExamSystem.Application.Features.Quizzes.Commands.Create;
using ExamSystem.Application.Features.Quizzes.Commands.PublishQuiz;
using ExamSystem.Application.Features.Quizzes.Commands.UnpublishQuiz;
using ExamSystem.Application.Features.Quizzes.Commands.Update;
using ExamSystem.Application.Features.Quizzes.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ExamSystem.API.Controllers;

[Route("api/admin/quizzes")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminQuizzesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminQuizzesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateQuizVM request)
    {
        var command = new CreateQuizCommand(new CreateQuizDto 
        { 
            DiplomaId = request.DiplomaId,
            DurationMinutes=request.DurationMinutes,
            MaxAttempts=request.MaxAttempts,
            PassScore=request.PassScore,
            Title=request.Title
        });
        var result = await _mediator.Send(command);

        if (result.Code == "422")
        {
            return UnprocessableEntity(result);
        }
        if (result.Code == "404")
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateQuizVM request)
    {
        var command = new UpdateQuizCommand(new UpdateQuizDto
        {
            Duration = request.Duration,
            Id = id,
            MaxAttempts = request.MaxAttempts,
            PassScore = request.PassScore,
            Title = request.Title
        });
    
        var result = await _mediator.Send(command);

        if (result.Code == "404")
        {
            return NotFound(result);
        }
        if (result.Code == "422")
        {
            return UnprocessableEntity(result);
        }

        return Ok(result);
    }

    [HttpPost("{quizId}/questions")]
    public async Task<IActionResult> AddQuestion([FromRoute] Guid quizId, [FromBody] CreateQuestionDto request)
    {
        var command = new AddQuestionOrchestratorCommand
        {
            QuizId = quizId,
            Dto = request
        };

        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [HttpGet("{id:guid}/validate")]
    public async Task<IActionResult> Validate([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new GetQuizValidationQuery(id));

        if (result.Code == "404")
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPatch("{id:guid}/publish")]
    public async Task<IActionResult> Publish([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new PublishQuizCommand(id));

        return result.Code switch
        {
            "200" => Ok(result),
            "404" => NotFound(result),
            "409" => Conflict(result),
            "422" => UnprocessableEntity(result),
            _ => BadRequest(result)
        };
    }

    [HttpPatch("{id:guid}/unpublish")]
    public async Task<IActionResult> Unpublish([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new UnpublishQuizCommand(id));

        return result.Code switch
        {
            "200" => Ok(result),
            "404" => NotFound(result),
            "409" => Conflict(result),
            _ => BadRequest(result)
        };
    }
}
