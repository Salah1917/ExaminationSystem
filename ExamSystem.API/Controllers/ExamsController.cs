using ExamSystem.API.ViewModels;
using ExamSystem.Application.Features.Exams.Commands.Create;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ExamsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateExamVM request)
        {
            var command = new CreateExamCommand(request.Title);
            var result = await _mediator.Send(command);
            return Ok(result);

        }
    }
}
