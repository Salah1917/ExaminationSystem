using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Domain.Enums;
using MediatR;
using System.Data;
using System.Security.Principal;

namespace ExamSystem.Application.IdentityFeatures.Login.Commands
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<LoginResultDto>>
    {
        private readonly IJwtTokenService jwtTokenService;
        private readonly IIdentityService identityService;
        private readonly IRefreshTokenService refreshTokenService;
        public LoginCommandHandler(IJwtTokenService jwtTokenService , IIdentityService identityService, IRefreshTokenService refreshTokenService)
        {
            this.jwtTokenService = jwtTokenService;
            this.identityService = identityService;
            this.refreshTokenService = refreshTokenService;
        }

        public async Task<ApiResponse<LoginResultDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {

            var user = await identityService.FindByEmailAsync(request.Email);

            if (user == null)
                return ResponseFactory.Failure<LoginResultDto>
                    ("INVALID_CREDENTIALS", "Invalid email or password.");
            
            bool isLockedOut = await identityService.IsLockedOutAsync(user.Id);

            if (isLockedOut)
                return ResponseFactory.Failure<LoginResultDto>
                    ("ACCOUNT_LOCKED", "Your account is locked. Please try again later.");

            //if (!user.EmailConfirmed)
            //    return ResponseFactory.Failure<LoginResultDto>
            //        ("EMAIL_NOT_CONFIRMED", "Please confirm your email before logging in.");

            //if (user.IsDeleted || user.AccountStatus != AccountStatus.Active)
            //    return ResponseFactory.Failure<LoginResultDto>
            //        ("ACCOUNT_INACTIVE", "Your account is inactive.");

            var passwordValid = await identityService.CheckPasswordAsync(user.Email , request.Password);

            if (!passwordValid)
            {
                var failedCounts = await identityService.IncrementFailedCountAsync(user.Id);
                if (failedCounts >= 5)
                {
                    await identityService.LockUserFor15MinutesAsync(user.Id);

                    return ResponseFactory.Failure<LoginResultDto>(
                    "AUTH_TOO_MANY_ATTEMPTS",
                    "Too many failed attempts. Account locked for 15 minutes.");
                }

                return ResponseFactory.Failure<LoginResultDto>
                    ("INVALID_CREDENTIALS", "Invalid email or password.");
            }

            await identityService.ResetAccessFailedCountAsync(user.Id);

            var roles = await identityService.GetRolesAsync(user.Id);
            var role = roles.FirstOrDefault() ?? "Student";

            var (accessToken, accessTokenExpiration) = 
                await jwtTokenService.GenerateAccessTokenAsync(user.Id, user.Email, role);

            await refreshTokenService.RevokeActiveRefreshTokensAsync(user.Id, cancellationToken);

            var refreshToken = jwtTokenService.GenerateRefreshToken();
            var refreshTokenExpiration = DateTime.UtcNow.AddDays(7);
            await refreshTokenService.SaveRefreshTokenAsync(user.Id, refreshToken, refreshTokenExpiration, cancellationToken);

            var result = new LoginResultDto
            {
                UserId = user.Id,
                Email = user.Email,
                Role = role,

                RefreshToken = refreshToken,
                RefreshTokenExpiresAtUtc = refreshTokenExpiration,

                AuthTokens = new AuthTokensDto
                {
                    AccessToken = accessToken,
                    AccessTokenExpiresAtUtc = accessTokenExpiration
                }
            };

            return ResponseFactory.Success(result, "LOGIN_SUCCESS", "Login successful.");
        }
    }
}
