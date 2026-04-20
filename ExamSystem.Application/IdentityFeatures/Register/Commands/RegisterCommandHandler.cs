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
    public RegisterCommandHandler(IIdentityService identityService, IUnitOfWork unitOfWork)
    {
        _identityService = identityService;
    }
    public async Task<ApiResponse<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var exists = await _identityService.IsEmailExistsAsync(request.Email);

        if (exists)
            return ResponseFactory.Failure<string>("409", "Email already exists", null);

       
            var result = await _identityService.CreateUserAsync(request.Email, request.Password, request.FullName);
        //role

        if (!result.Success)
            return ResponseFactory.Failure<string>("422", string.Join(", ", result.Errors));

        return ResponseFactory.Success("201", "User created");
    }
}

