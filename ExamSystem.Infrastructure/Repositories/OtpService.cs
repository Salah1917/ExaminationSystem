using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Domain.Entities.Users;
using ExamSystem.Domain.Enums;
using ExamSystem.Infrastructure.Identity;
using ExamSystem.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;

namespace ExamSystem.Infrastructure.Repositories;

public class OtpService : IOtpService
{
    private readonly AppDBcontext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMemoryCache _memoryCache;

    public OtpService(AppDBcontext dbContext, UserManager<ApplicationUser> userManager, IMemoryCache memoryCache)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _memoryCache = memoryCache;
    }

    public async Task<(bool Success, string Message)> VerifyOtpAsync(string email, string code)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return (false, "User not found.");

        var otpRecord = await _dbContext.OtpCodes
            .Where(o => o.Email == email && !o.IsUsed && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otpRecord == null)
            return (false, "OTP does not exist or has already been used.");

        if (otpRecord.AttemptCount >= 5)
            return (false, "Maximum OTP verification attempts reached. Please request a new OTP.");

        if (otpRecord.ExpiresAt < DateTime.UtcNow)
        {
            otpRecord.IsUsed = true; // Mark expired
            _dbContext.OtpCodes.Update(otpRecord);
            await _dbContext.SaveChangesAsync();
            return (false, "OTP has expired.");
        }

        if (otpRecord.CodeHash != code) // Ideally verify hash if hashed, but text says plain code
        {
            otpRecord.AttemptCount++;
            int attemptsLeft = 5 - otpRecord.AttemptCount;
            _dbContext.OtpCodes.Update(otpRecord);
            await _dbContext.SaveChangesAsync();

            if (otpRecord.AttemptCount >= 5)
                return (false, "Maximum OTP verification attempts reached. OTP locked.");

            return (false, $"Incorrect OTP. You have {attemptsLeft} attempts left before lock.");
        }

        // Correct OTP
        otpRecord.IsUsed = true;
        _dbContext.OtpCodes.Update(otpRecord);

        user.AccountStatus = AccountStatus.Active;
        user.EmailConfirmed = true;
        await _userManager.UpdateAsync(user);

        await _dbContext.SaveChangesAsync();

        return (true, "OTP verified successfully. User is now active.");
    }

    public async Task<(bool Success, string Message, string? GeneratedOtp)> GenerateAndSendOtpAsync(string email, string? ipAddress)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return (false, "User not found.", null);

        // 1. IP Rate Limiting (3 per hour)
        string ipKey = $"OTP_IP_{ipAddress}";
        if (!string.IsNullOrEmpty(ipAddress))
        {
            var ipCount = _memoryCache.GetOrCreate(ipKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return 0;
            });

            if (ipCount >= 3)
                return (false, "Rate limit exceeded for this IP. Try again later.", null);
        }

        // 2. Email Rate Limiting (3 per hour) via DB
        var timeThreshold = DateTime.UtcNow.AddHours(-1);
        var emailOtpCount = await _dbContext.OtpCodes
            .CountAsync(o => o.Email == email && o.CreatedAt >= timeThreshold);

        if (emailOtpCount >= 3)
            return (false, "Rate limit exceeded for this Email. Max 3 OTPs per hour.", null);

        // Update Cache Count if IP exists
        if (!string.IsNullOrEmpty(ipAddress))
        {
            var currentCount = _memoryCache.Get<int>(ipKey);
            _memoryCache.Set(ipKey, currentCount + 1, TimeSpan.FromHours(1));
        }

        //Generate 6 - digit cryptographically secure OTP
       var randomCode = RandomNumberGenerator.GetInt32(100000, 999999).ToString();



        var newOtp = new OtpCode
        {
            Email = email,
            CodeHash = randomCode, // CodeHash refers to plain code based on context unless instructed to hash
            ExpiresAt = DateTime.UtcNow.AddMinutes(10), // Expires in 10m
            AttemptCount = 0,
            ResendCount = emailOtpCount + 1,
            IsUsed = false,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.OtpCodes.Add(newOtp);
        await _dbContext.SaveChangesAsync();

        return (true, "OTP generated successfully.", randomCode);
    }
}
