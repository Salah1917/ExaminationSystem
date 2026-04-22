using ExamSystem.API.ViewModels.Quizzes;
using ExamSystem.Application.DTOs.Questions;
using ExamSystem.Application.DTOs.Quizzes;
using ExamSystem.Application.Features.Questions.Orchestrator;
using ExamSystem.Application.Features.Quizzes.Commands.Create;
using ExamSystem.Application.Features.Quizzes.Commands.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ExamSystem.API.Controllers;

[Route("api/admin/quizzes")]
[ApiController]
public class AdminQuizzesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminQuizzesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    //[Authorize(Roles = "Admin")]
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
}
