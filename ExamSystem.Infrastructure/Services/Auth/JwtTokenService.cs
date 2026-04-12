using ExamSystem.Application.Interfaces.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ExamSystem.Infrastructure.Services.Auth
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public Task<(string Token, DateTime ExpiresAtUtc)> GenerateAccessTokenAsync(Guid UserId, string Email, string role)
        {
            var jwtSeaction = configuration.GetSection("Jwt");

            var secretKey = jwtSeaction["SecretKey"];
            var issuer = jwtSeaction["Issuer"];
            var audience = jwtSeaction["Audience"];
            var expiresInMinutes = int.Parse(jwtSeaction["AccessTokenExpiryMinutes"]!);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Sub, UserId.ToString()),
                new(JwtRegisteredClaimNames.Email, Email),
                new("user_id", UserId.ToString()),
                new(ClaimTypes.NameIdentifier, UserId.ToString()),
                new(ClaimTypes.Email, Email),
                new(ClaimTypes.Role, role),
                new("role", role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var credntials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresAtUtc = DateTime.UtcNow.AddMinutes(expiresInMinutes);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires:expiresAtUtc,
                signingCredentials: credntials
            );

            var tokenHandler = new JwtSecurityTokenHandler().WriteToken(token);
            
            return Task.FromResult((tokenHandler, expiresAtUtc));
        }

        public string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(randomBytes);
        }
    }
}
