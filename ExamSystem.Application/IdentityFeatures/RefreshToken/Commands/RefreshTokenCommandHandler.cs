using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Domain.Enums;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.IdentityFeatures.RefreshToken.Commands
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ApiResponse<AuthTokensDto>>
    {
        private readonly IRefreshTokenService refreshTokenService;
        private readonly IJwtTokenService jwtTokenService;
        private readonly IIdentityService identityService;

        public RefreshTokenCommandHandler(
            IRefreshTokenService refreshTokenService,
            IJwtTokenService jwtTokenService,
            IIdentityService identityService)
        {
            this.refreshTokenService = refreshTokenService;
            this.jwtTokenService = jwtTokenService;
            this.identityService = identityService;
        }

        public async Task<ApiResponse<AuthTokensDto>> Handle(
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            var rotation = await refreshTokenService.RotateRefreshTokenAsync(request.RefreshToken, cancellationToken);

            if (!rotation.Success)
            {
                return rotation.ErrorCode switch
                {
                    "REFRESH_TOKEN_REUSE_DETECTED" => ResponseFactory.Failure<AuthTokensDto>(
                        rotation.ErrorCode, rotation.ErrorMessage),
                    _ => ResponseFactory.Failure<AuthTokensDto>(
                        rotation.ErrorCode ?? "INVALID_REFRESH_TOKEN",
                        rotation.ErrorMessage ?? "Invalid or expired refresh token.")
                };
            }

            var user = await identityService.FindByIdAsync(rotation.UserId);
            if (user == null || user.IsDeleted || user.AccountStatus != AccountStatus.Active)
            {
                return ResponseFactory.Failure<AuthTokensDto>("ACCOUNT_INACTIVE", "Account is inactive.");
            }

            var roles = await identityService.GetRolesAsync(rotation.UserId);
            var role = roles.FirstOrDefault() ?? "Student";

            var (accessToken, accessTokenExpiration) =
                await jwtTokenService.GenerateAccessTokenAsync(rotation.UserId, user.Email, role);

            return ResponseFactory.Success(new AuthTokensDto
            {
                AccessToken = accessToken,
                AccessTokenExpiresAtUtc = accessTokenExpiration,
                RefreshToken = rotation.NewTokenPlaintext,
                RefreshTokenExpiresAtUtc = rotation.NewExpiresAt
            }, "TOKEN_REFRESHED", "Token refreshed successfully.");
        }
    }
}
