using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.Interfaces.Auth;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace ExamSystem.Application.IdentityFeatures.Register.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<string>>
{
    private readonly IIdentityService _identityService;
    private readonly IOtpService _OtpService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUnitOfWork _unitOfWork;
    public RegisterCommandHandler(IIdentityService identityService, IOtpService otpService, IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
    {
        _identityService = identityService;
        _OtpService = otpService;
        _httpContextAccessor = httpContextAccessor;
        _unitOfWork = unitOfWork;
    }
    public async Task<ApiResponse<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var exists = await _identityService.IsEmailExistsAsync(request.Email);

        if (exists)
            return ResponseFactory.Failure<string>("409", "Email already exists", null);

       
            var result = await _identityService.CreateUserAsync(request.Email, request.Password, request.FullName);

        if (!result.Success)
            return ResponseFactory.Failure<string>("422", string.Join(", ", result.Errors));
        var ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
        await _OtpService.GenerateAndSendOtpAsync(new GenerateOtpInputDto { Email = request.Email,IpAddress=ipAddress});

        return ResponseFactory.Success("201", "User created");
    }
}

