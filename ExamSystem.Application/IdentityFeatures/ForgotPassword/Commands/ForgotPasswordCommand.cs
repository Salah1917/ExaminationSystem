using ExamSystem.Application.Common.Responses;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.ForgotPassword.Commands;

public class ForgotPasswordCommand : IRequest<ApiResponse<ForgotPasswordResponse>>
{
    public string Email { get; set; }

    public ForgotPasswordCommand(string email)
    {
        Email = email;
    }
}

public class ForgotPasswordResponse
{
    public string Message { get; set; } = "If an account exists with this email, a password reset link has been sent.";
    public string? Token { get; set; } // Only for development; in real life it will be an email with a link to reset password
}
