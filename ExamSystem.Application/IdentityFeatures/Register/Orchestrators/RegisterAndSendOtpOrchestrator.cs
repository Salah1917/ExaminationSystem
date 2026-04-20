using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.IdentityFeatures.GenrateOtp.Commands;
using ExamSystem.Application.IdentityFeatures.Register.Commands;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.Register.Orchestrators;

public record RegisterAndSendOtpOrchestrator(string Email, string Password, string FullName) : IRequest<ApiResponse<string>>;

public class RegisterAndSendOtpOrchestratorHandler : IRequestHandler<RegisterAndSendOtpOrchestrator, ApiResponse<string>>
{
    private readonly IMediator _mediator;
    public RegisterAndSendOtpOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }
    public async Task<ApiResponse<string>> Handle(RegisterAndSendOtpOrchestrator request, CancellationToken cancellationToken)
    {
        var registerCommand = new RegisterCommand(request.Email, request.Password, request.FullName);
        var result = await _mediator.Send(registerCommand, cancellationToken);
        if (!result.Success)
            return result;
        else
        {
            var otpCommand = new GeneratOtpCommand(request.Email);
            var otpResult = await _mediator.Send(otpCommand, cancellationToken);
              return otpResult;
        }   
    }
}