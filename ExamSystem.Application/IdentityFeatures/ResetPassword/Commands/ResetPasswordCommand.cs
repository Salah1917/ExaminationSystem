using ExamSystem.Application.Common.Responses;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.ResetPassword.Commands;

public class ResetPasswordCommand : IRequest<ApiResponse<ResetPasswordResponse>>
{
    public string Email { get; set; }
    public string Token { get; set; }
    public string NewPassword { get; set; }
    public string ConfirmPassword { get; set; }

    public ResetPasswordCommand(string email, string token, string newPassword, string confirmPassword)
    {
        Email = email;
        Token = token;
        NewPassword = newPassword;
        ConfirmPassword = confirmPassword;
    }
}

public class ResetPasswordResponse
{
    public string Message { get; set; } = "Password has been reset successfully.";
}
