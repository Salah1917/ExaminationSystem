using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Interfaces.Auth
{
    public class RefreshTokenRotationResult
    {
        public bool Success { get; set; }
        public Guid UserId { get; set; }
        public string? NewTokenPlaintext { get; set; }
        public DateTime? NewExpiresAt { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public interface IRefreshTokenService
    {
        Task SaveRefreshTokenAsync(
            Guid userId,
            string refreshToken,
            DateTime expiresAtUtc,
            CancellationToken cancellationToken = default);

        Task RevokeActiveRefreshTokensAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Validates a refresh token, rotates it on success, and detects reuse.
        /// </summary>
        /// <param name="refreshToken">Plaintext refresh token from the cookie.</param>
        /// <param name="cancellationToken"></param>
        Task<RefreshTokenRotationResult> RotateRefreshTokenAsync(
            string refreshToken,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Revokes the entire token family/session for a user (token reuse attack response).
        /// </summary>
        Task RevokeTokenFamilyAsync(
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
