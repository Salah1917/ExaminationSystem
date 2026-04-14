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
        var result = await _otpService.GenerateAndSendOtpAsync(request.Email, request.IpAddress);

        if (!result.Success)
            return ResponseFactory.Failure<string>("400", result.Message, null);

        // Simulation: We are returning the OTP directly in the API response data, but normally we'd return success and email it.
        var dataResponse = new ApiResponse<string>
        {
            Success = true,
            Code = "200",
            Message = result.Message,
            Data = result.GeneratedOtp // Simulating the sending here as requested
        };
        
        return dataResponse;
    }
}
