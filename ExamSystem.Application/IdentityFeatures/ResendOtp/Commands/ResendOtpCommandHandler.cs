using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces.Auth;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.ResendOtp.Commands;

public class ResendOtpCommandHandler : IRequestHandler<ResendOtpCommand, ApiResponse<string>>
{
    private readonly IOtpService _otpService;

    public ResendOtpCommandHandler(IOtpService otpService)
    {
        _otpService = otpService;
    }

    public async Task<ApiResponse<string>> Handle(ResendOtpCommand request, CancellationToken cancellationToken)
    {
        var result = await _otpService.GenerateAndSendOtpAsync(request.OtpInputDto);

        if (!result.Success)
            return ResponseFactory.Failure<string>("400", result.Message, null);

        // OTP must be delivered out-of-band (e.g. email); never return the plaintext code over HTTP.
        var dataResponse = new ApiResponse<string>
        {
            Success = true,
            Code = "200",
            Message = result.Message,
            Data = null // result.GeneratedOtp is intentionally null; no email sender is wired up
        };
        
        return dataResponse;
    }
}
