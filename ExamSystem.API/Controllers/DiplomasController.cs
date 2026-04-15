using ExamSystem.API.ViewModels.Diplomas;
using ExamSystem.Application.Features.Diplomas.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiplomasController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DiplomasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateDiploma(CreateDiplomaViewModel request)
        {
            var result = await _mediator.Send(new CreateDiplomaCommand(request.Title, request.Description));
            return Ok(result);
        }
    }
}
