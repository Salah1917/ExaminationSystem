using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Domain.Entities.Users;
using ExamSystem.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Services.Auth
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IRefreshTokenRepository refreshTokenRepository;

        public RefreshTokenService(IRefreshTokenRepository refreshTokenRepository)
        {
            this.refreshTokenRepository = refreshTokenRepository;
        }

        public async Task RevokeActiveRefreshTokensAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var activeTokens = await refreshTokenRepository.GetActiveTokensByUserIdAsync(userId, cancellationToken);

            foreach(var token in activeTokens)
            {
                token.IsRevoked = true;
                token.RevokedAt = DateTime.UtcNow;
            }

            await refreshTokenRepository.SaveChangesAsync(cancellationToken);
            
        }

        public async Task SaveRefreshTokenAsync(Guid userId, string refreshToken, DateTime expiresAtUtc, CancellationToken cancellationToken = default)
        {
            var entity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Token = refreshToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiresAtUtc,
                IsRevoked = false,
                IsUsed = false
            };

            await refreshTokenRepository.AddAsync(entity, cancellationToken);
            await refreshTokenRepository.SaveChangesAsync(cancellationToken);
        }
    }
}
