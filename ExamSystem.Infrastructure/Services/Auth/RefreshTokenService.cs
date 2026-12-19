using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Domain.Entities.Users;
using ExamSystem.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Services.Auth
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IRefreshTokenRepository refreshTokenRepository;
        private readonly ILogger<RefreshTokenService> _logger;

        public RefreshTokenService(IRefreshTokenRepository refreshTokenRepository, ILogger<RefreshTokenService> logger)
        {
            this.refreshTokenRepository = refreshTokenRepository;
            this._logger = logger;
        }

        public async Task RevokeActiveRefreshTokensAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var activeTokens = await refreshTokenRepository.GetActiveTokensByUserIdAsync(userId, cancellationToken);

            foreach (var token in activeTokens)
            {
                token.IsRevoked = true;
                token.RevokedAt = DateTime.UtcNow;
            }

            await refreshTokenRepository.SaveChangesAsync(cancellationToken);
        }

        public async Task RevokeTokenFamilyAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            // Token reuse attack detected: revoke all active sessions for this user.
            var activeTokens = await refreshTokenRepository.GetActiveTokensByUserIdAsync(userId, cancellationToken);

            foreach (var token in activeTokens)
            {
                token.IsRevoked = true;
                token.RevokedAt = DateTime.UtcNow;
                token.UpdatedAt = DateTime.UtcNow;
            }

            await refreshTokenRepository.SaveChangesAsync(cancellationToken);
        }

        public async Task SaveRefreshTokenAsync(Guid userId, string refreshToken, DateTime expiresAtUtc, CancellationToken cancellationToken = default)
        {
            var entity = new RefreshToken
            {
                UserId = userId,
                TokenHash = HashToken(refreshToken), // Never store plaintext
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiresAtUtc,
                IsRevoked = false,
                IsUsed = false
            };

            await refreshTokenRepository.AddAsync(entity, cancellationToken);
            await refreshTokenRepository.SaveChangesAsync(cancellationToken);
        }

        public async Task<RefreshTokenRotationResult> RotateRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            var result = new RefreshTokenRotationResult();

            var tokenHash = HashToken(refreshToken);
            var storedToken = await refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

            if (storedToken == null)
            {
                _logger.LogWarning(
                    "Refresh token validation failed: token not found {CorrelationId}",
                    "unknown");
                result.Success = false;
                result.ErrorCode = "INVALID_REFRESH_TOKEN";
                result.ErrorMessage = "Invalid or expired refresh token.";
                return result;
            }

            if (storedToken.IsRevoked || storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                _logger.LogWarning(
                    "Refresh token validation failed: revoked or expired {UserId} {CorrelationId}",
                    storedToken.UserId,
                    "unknown");
                result.Success = false;
                result.ErrorCode = "REFRESH_TOKEN_REVOKED_OR_EXPIRED";
                result.ErrorMessage = "Refresh token is revoked or expired.";
                return result;
            }

            // Reuse detection: token already marked as used -> token reuse attack
            if (storedToken.IsUsed)
            {
                _logger.LogWarning(
                    "Refresh token REUSE DETECTED - revoking token family {UserId} {CorrelationId}",
                    storedToken.UserId,
                    "unknown");
                await RevokeTokenFamilyAsync(storedToken.UserId, cancellationToken);

                result.Success = false;
                result.ErrorCode = "REFRESH_TOKEN_REUSE_DETECTED";
                result.ErrorMessage = "Token reuse detected. All sessions revoked.";
                return result;
            }

            // Rotate: mark old token as used + revoked
            storedToken.IsUsed = true;
            storedToken.UsedAt = DateTime.UtcNow;
            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;
            storedToken.UpdatedAt = DateTime.UtcNow;

            // Generate and save new token
            var newToken = GenerateRefreshToken();
            var newTokenExpiresAt = DateTime.UtcNow.AddDays(7);

            var newEntity = new RefreshToken
            {
                UserId = storedToken.UserId,
                TokenHash = HashToken(newToken), // Never store plaintext
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = newTokenExpiresAt,
                IsRevoked = false,
                IsUsed = false,
                ReplacedByToken = tokenHash // Chain to the rotated token
            };

            await refreshTokenRepository.AddAsync(newEntity, cancellationToken);
            await refreshTokenRepository.SaveChangesAsync(cancellationToken);

            result.Success = true;
            result.UserId = storedToken.UserId;
            result.NewTokenPlaintext = newToken;
            result.NewExpiresAt = newTokenExpiresAt;

            _logger.LogInformation(
                "Refresh token rotated {UserId} {CorrelationId}",
                storedToken.UserId,
                "unknown");

            return result;
        }

        private static string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(hashedBytes);
        }

        private static string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(randomBytes);
        }
    }
}
