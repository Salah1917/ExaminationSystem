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
}
