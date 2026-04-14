using ExamSystem.API.ViewModels;
using ExamSystem.Application.IdentityFeatures.GetOtp.Queries;
using ExamSystem.Application.IdentityFeatures.Register.Commands;
using ExamSystem.Application.IdentityFeatures.ResendOtp.Commands;
using ExamSystem.Application.IdentityFeatures.VerifyOtp.Commands;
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

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpVM request)
        {
            var command = new VerifyOtpCommand(request.Email, request.Code);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp(ResendOtpVM request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var command = new ResendOtpCommand(request.Email, ipAddress);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
