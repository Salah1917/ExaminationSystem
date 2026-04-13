using ExamSystem.Application.IdentityFeatures.ForgotPassword.Commands;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Application.Common.Responses;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.ForgotPassword.Handlers;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ApiResponse<ForgotPasswordResponse>>
{
    private readonly IPasswordResetService _passwordResetService;

    public ForgotPasswordCommandHandler(IPasswordResetService passwordResetService)
    {
        _passwordResetService = passwordResetService;
    }

    public async Task<ApiResponse<ForgotPasswordResponse>> Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var (success, token, error) = await _passwordResetService.GenerateResetTokenAsync(request.Email);

        // Always return 200 to prevent email enumeration
        var response = new ForgotPasswordResponse
        {
            Token = token // null if user does not exist
        };

        return new ApiResponse<ForgotPasswordResponse>
        {
            Success = true,
            Message = "If an account exists with this email, a password reset link has been sent.",
            Data = response
        };
    }
}
