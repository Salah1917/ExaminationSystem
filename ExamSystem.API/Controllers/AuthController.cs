using ExamSystem.API.ViewModels;
using ExamSystem.Application.IdentityFeatures.Register.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterVM request)
        {
            var command = new RegisterCommand(request.Email, request.Password, request.FullName);
            var result = await _mediator.Send(command);
            return Ok(result);

        }
    }
}
