using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Application.Interfaces.Email;
using ExamSystem.Domain.Entities.Users;
using ExamSystem.Infrastructure.Identity;
using ExamSystem.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace ExamSystem.Infrastructure.Repositories;

public class PasswordResetService : IPasswordResetService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDBcontext _context;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<PasswordResetService> _logger;
    private const int TokenExpirationMinutes = 15;

    public PasswordResetService(
        UserManager<ApplicationUser> userManager,
        AppDBcontext context,
        IEmailSender emailSender,
        ILogger<PasswordResetService> logger)
    {
        _userManager = userManager;
        _context = context;
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task<(bool Success, string Token, string? Error)> GenerateResetTokenAsync(string email)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                // Don't reveal if user exists
                return (true, null!, null);
            }

            // Generate a secure random token
            var token = GenerateSecureToken();
            var tokenHash = HashToken(token);

            // Invalidate previous tokens
            var previousTokens = await _context.PasswordResetTokens
                .Where(t => t.UserId == user.Id && !t.IsUsed && !t.IsDeleted)
                .ToListAsync();

            foreach (var prevToken in previousTokens)
            {
                prevToken.IsDeleted = true;
                prevToken.UpdatedAt = DateTime.UtcNow;
            }

            // Create new token
            var resetToken = new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = tokenHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(TokenExpirationMinutes),
                IsUsed = false,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.PasswordResetTokens.Add(resetToken);
            await _context.SaveChangesAsync();

            // Deliver reset token out-of-band via email. Never return the raw token over HTTP.
            try
            {
                await _emailSender.SendEmailAsync(
                    email,
                    "Password Reset - ExamSystem",
                    $"Your password reset token is: {token}. It expires in {TokenExpirationMinutes} minutes.",
                    isHtml: false);

                _logger.LogInformation(
                    "Password reset email sent to {Email}",
                    email);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to send password reset email to {Email}",
                    email);
            }

            // Return the raw token (should be sent via email)
            return (true, token, null);
        }
        catch (Exception ex)
        {
            return (false, null!, ex.Message);
        }
    }

    public async Task<(bool IsValid, string? Error)> ValidateResetTokenAsync(string email, string token)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return (false, "Invalid request.");
            }

            var tokenHash = HashToken(token);

            var resetToken = await _context.PasswordResetTokens
                .FirstOrDefaultAsync(t => 
                    t.UserId == user.Id && 
                    t.TokenHash == tokenHash && 
                    !t.IsDeleted);

            if (resetToken == null)
            {
                return (false, "Invalid or expired reset token.");
            }

            if (resetToken.IsUsed)
            {
                return (false, "This reset token has already been used.");
            }

            if (resetToken.ExpiresAt < DateTime.UtcNow)
            {
                return (false, "This reset token has expired.");
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<(bool Success, string? Error)> ResetPasswordAsync(string email, string token, string newPassword)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return (false, "User not found.");
            }

            // Validate token
            var (isValid, error) = await ValidateResetTokenAsync(email, token);
            if (!isValid)
            {
                return (false, error);
            }

            // Remove existing password and set new one
            var removeResult = await _userManager.RemovePasswordAsync(user);
            if (!removeResult.Succeeded)
            {
                return (false, "Failed to remove old password.");
            }

            var addResult = await _userManager.AddPasswordAsync(user, newPassword);
            if (!addResult.Succeeded)
            {
                var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                return (false, errors);
            }

            // Mark token as used
            var tokenHash = HashToken(token);
            var resetToken = await _context.PasswordResetTokens
                .FirstOrDefaultAsync(t => 
                    t.UserId == user.Id && 
                    t.TokenHash == tokenHash && 
                    !t.IsDeleted);

            if (resetToken != null)
            {
                resetToken.IsUsed = true;
                resetToken.UpdatedAt = DateTime.UtcNow;
                _context.PasswordResetTokens.Update(resetToken);
            }

            // Invalidate all sessions
            await InvalidateUserSessionsAsync(user.Id);

            await _context.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    private string GenerateSecureToken()
    {
        var randomNumber = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }

    private string HashToken(string token)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    private async Task InvalidateUserSessionsAsync(Guid userId)
    {
        try
        {
            // Invalidate all refresh tokens
            var refreshTokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && !rt.IsRevoked)
                .ToListAsync();

            foreach (var refreshToken in refreshTokens)
            {
                refreshToken.IsRevoked = true;
            }

            _context.RefreshTokens.UpdateRange(refreshTokens);
            await _context.SaveChangesAsync();
        }
        catch
        {
            // Log later
        }
    }
}
