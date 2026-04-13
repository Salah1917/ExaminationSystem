using ExamSystem.Application.IdentityFeatures.ResetPassword.Commands;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Application.Common.Responses;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.ResetPassword.Handlers;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ApiResponse<ResetPasswordResponse>>
{
    private readonly IPasswordResetService _passwordResetService;

    public ResetPasswordCommandHandler(IPasswordResetService passwordResetService)
    {
        _passwordResetService = passwordResetService;
    }

    public async Task<ApiResponse<ResetPasswordResponse>> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        if (request.NewPassword != request.ConfirmPassword)
        {
            return new ApiResponse<ResetPasswordResponse>
            {
                Success = false,
                Message = "Passwords do not match.",
                Errors = new List<string> { "NewPassword", "ConfirmPassword" }
            };
        }

        var (isValid, validationError) = await _passwordResetService.ValidateResetTokenAsync(request.Email, request.Token);

        if (!isValid)
        {
            return new ApiResponse<ResetPasswordResponse>
            {
                Success = false,
                Message = validationError ?? "Invalid or expired reset token.",
                Errors = new List<string> { "Token" }
            };
        }

        var (success, error) = await _passwordResetService.ResetPasswordAsync(request.Email, request.Token, request.NewPassword);

        if (!success)
        {
            return new ApiResponse<ResetPasswordResponse>
            {
                Success = false,
                Message = error ?? "Failed to reset password.",
                Errors = new List<string> { "Password" }
            };
        }

        return new ApiResponse<ResetPasswordResponse>
        {
            Success = true,
            Message = "Password has been reset successfully.",
            Data = new ResetPasswordResponse()
        };
    }
}
