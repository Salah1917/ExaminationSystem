using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Interfaces.Auth
{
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
    }
}
