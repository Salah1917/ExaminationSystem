using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces.Auth;
using MediatR;

namespace ExamSystem.Application.IdentityFeatures.GetOtp.Queries;

public class GetOtpQueryHandler : IRequestHandler<GetOtpQuery, ApiResponse<string>>
{
    private readonly IOtpService _otpService;

    public GetOtpQueryHandler(IOtpService otpService)
    {
        _otpService = otpService;
    }

    public async Task<ApiResponse<string>> Handle(GetOtpQuery request, CancellationToken cancellationToken)
    {
        var result = await _otpService.GetActiveOtpAsync(request.Email);

        if (!result.Success)
            return ResponseFactory.Failure<string>("404", result.Message, null);

        return new ApiResponse<string>
        {
            Success = true,
            Code = "200",
            Message = result.Message,
            Data = result.OtpCode
        };
    }
}
