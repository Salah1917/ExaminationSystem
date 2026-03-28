using ExamSystem.API.ViewModels;
using ExamSystem.Application.Features.Exams.Commands.Create;
using ExamSystem.Application.Features.Exams.Query.GetExams;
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
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] getAllExamsVM request)
        {
            var Query = new GetExamsQuery(request.pageNumber, request.pageSize);
            var result = await _mediator.Send(Query);
            return Ok(result);
        }
    }
}
