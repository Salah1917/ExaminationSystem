using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces.Auth;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.VerifyOtp.Commands;

public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, ApiResponse<string>>
{
    private readonly IOtpService _otpService;

    public VerifyOtpCommandHandler(IOtpService otpService)
    {
        _otpService = otpService;
    }

    public async Task<ApiResponse<string>> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        var result = await _otpService.VerifyOtpAsync(request.Email, request.Code);

        if (!result.Success)
            return ResponseFactory.Failure<string>("400", result.Message, null);

        return ResponseFactory.Success("200", result.Message);
    }
}
