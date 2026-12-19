using ExamSystem.API.ViewModels;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.IdentityFeatures.ForgotPassword.Commands;
using ExamSystem.Application.IdentityFeatures.GenrateOtp.Commands;
using ExamSystem.Application.IdentityFeatures.Login.Commands;
using ExamSystem.Application.IdentityFeatures.RefreshToken.Commands;
using ExamSystem.Application.IdentityFeatures.Register.Orchestrators;
using ExamSystem.Application.IdentityFeatures.ResendOtp.Commands;
using ExamSystem.Application.IdentityFeatures.ResetPassword.Commands;
using ExamSystem.Application.IdentityFeatures.VerifyOtp.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ExamSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IMediator mediator, ILogger<AuthController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterVM request)
        {
            //var command = new RegisterCommand(request.Email, request.Password, request.FullName);
            var command = new RegisterAndSendOtpOrchestrator(request.Email, request.Password, request.FullName);
            var result = await _mediator.Send(command);
            return Ok(result);

        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpVM request)
        {
            var command = new VerifyOtpCommand(new VerifyOtpInputDto { Email = request.Email, Code = request.Code });
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp(ResendOtpVM request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var command = new ResendOtpCommand(new GenerateOtpInputDto { Email = request.Email, IpAddress = ipAddress });
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        [HttpPost("Genrate-otp")]
        public async Task<IActionResult> GenrateOtp(GenerateOtpDto request)
        {
            var command = new GeneratOtpCommand(request.Email);
            var result = await _mediator.Send(command);

            return Ok(result);
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login(LoginRequestViewModel request)
        {
            var correlationId = HttpContext.Items["CorrelationId"]?.ToString() ?? "unknown";
            _logger.LogInformation(
                "Login attempt {Email} {CorrelationId}",
                request.Email,
                correlationId);

            var command = new LoginCommand(request.Email, request.Password);
            var response = await _mediator.Send(command);

            if (!response.Success)
            {
                _logger.LogWarning(
                    "Login failed {Email} {Code} {CorrelationId}",
                    request.Email,
                    response.Code,
                    correlationId);

                return response.Code switch
                {
                    "EMAIL_NOT_CONFIRMED" => StatusCode(StatusCodes.Status403Forbidden, response),
                    "ACCOUNT_INACTIVE" => StatusCode(StatusCodes.Status403Forbidden, response),
                    "ACCOUNT_LOCKED" => StatusCode(StatusCodes.Status429TooManyRequests, response),
                    "AUTH_TOO_MANY_ATTEMPTS" => StatusCode(StatusCodes.Status429TooManyRequests, response),
                    "INVALID_CREDENTIALS" => StatusCode(StatusCodes.Status401Unauthorized, response),
                    "VALIDATION_ERROR" => BadRequest(response),
                    _ => BadRequest(response)
                };
            }

            _logger.LogInformation(
                "Login success {Email} {CorrelationId}",
                request.Email,
                correlationId);

            var refreshToken = response.Data!.RefreshToken;
            var refreshTokenExpiresAtUtc = response.Data.RefreshTokenExpiresAtUtc;

            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = refreshTokenExpiresAtUtc,
                IsEssential = true
            });

            response.Data.RefreshToken = string.Empty;

            return Ok(response);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var correlationId = HttpContext.Items["CorrelationId"]?.ToString() ?? "unknown";
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
            {
                _logger.LogWarning(
                    "Refresh attempt missing refresh token cookie {CorrelationId}",
                    correlationId);

                return Unauthorized(ResponseFactory.Failure<string>("MISSING_REFRESH_TOKEN", "Refresh token cookie is missing."));
            }

            _logger.LogInformation(
                "Refresh attempt {CorrelationId}",
                correlationId);

            var command = new RefreshTokenCommand(refreshToken);
            var result = await _mediator.Send(command);

            if (!result.Success)
            {
                _logger.LogWarning(
                    "Refresh failed {Code} {CorrelationId}",
                    result.Code,
                    correlationId);

                return result.Code switch
                {
                    "REFRESH_TOKEN_REUSE_DETECTED" => StatusCode(StatusCodes.Status401Unauthorized, result),
                    "INVALID_REFRESH_TOKEN" => StatusCode(StatusCodes.Status401Unauthorized, result),
                    "REFRESH_TOKEN_REVOKED_OR_EXPIRED" => StatusCode(StatusCodes.Status401Unauthorized, result),
                    "ACCOUNT_INACTIVE" => StatusCode(StatusCodes.Status403Forbidden, result),
                    _ => BadRequest(result)
                };
            }

            _logger.LogInformation(
                "Refresh success {CorrelationId}",
                correlationId);

            var newRefreshToken = result.Data!.RefreshToken;
            var newRefreshTokenExpiresAt = result.Data.RefreshTokenExpiresAtUtc;

            if (!string.IsNullOrEmpty(newRefreshToken) && newRefreshTokenExpiresAt.HasValue)
            {
                Response.Cookies.Append("refreshToken", newRefreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = newRefreshTokenExpiresAt.Value,
                    IsEssential = true
                });
            }

            result.Data.RefreshToken = string.Empty;

            return Ok(result);
        }

        //takes email and gives a token to validate the reseting
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordVM request)
        {
            var command = new ForgotPasswordCommand(request.Email);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        //takes the token and new password to reset
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM request)
        {
            var command = new ResetPasswordCommand(request.Email, request.Token, request.NewPassword, request.ConfirmPassword);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
