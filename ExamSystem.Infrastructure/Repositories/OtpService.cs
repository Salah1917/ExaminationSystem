using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Application.Interfaces.Email;
using ExamSystem.Domain.Entities.Students;
using ExamSystem.Domain.Entities.Users;
using ExamSystem.Domain.Enums;
using ExamSystem.Infrastructure.Identity;
using ExamSystem.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace ExamSystem.Infrastructure.Repositories;

public class OtpService : IOtpService
{
    private readonly AppDBcontext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMemoryCache _memoryCache;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<OtpService> _logger;

    public OtpService(
        AppDBcontext dbContext,
        UserManager<ApplicationUser> userManager,
        IMemoryCache memoryCache,
        IEmailSender emailSender,
        ILogger<OtpService> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _memoryCache = memoryCache;
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task<VerifyOtpOutputDto> VerifyOtpAsync(VerifyOtpInputDto verifyOtpInput)
    {
        var user = await _userManager.FindByEmailAsync(verifyOtpInput.Email);
        if (user == null)
            return new VerifyOtpOutputDto {Success = false,Message= "User not found." }; //(false, "User not found.");

        var otpRecord = await _dbContext.OtpCodes
            .Where(o => o.Email == verifyOtpInput.Email && !o.IsUsed && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otpRecord == null)
            return new VerifyOtpOutputDto { Success = false, Message = "OTP does not exist or has already been used." };// (false, "OTP does not exist or has already been used.");

        if (otpRecord.AttemptCount >= 5)
            return new VerifyOtpOutputDto { Success = false, Message = "Maximum OTP verification attempts reached. Please request a new OTP." }; //(false, "Maximum OTP verification attempts reached. Please request a new OTP.");

        if (otpRecord.ExpiresAt < DateTime.UtcNow)
        {
            otpRecord.IsUsed = true; // Mark expired
            _dbContext.OtpCodes.Update(otpRecord);
            await _dbContext.SaveChangesAsync();
            return new VerifyOtpOutputDto { Success = false, Message = "OTP has expired." };// (false, "OTP has expired.");
        }

        if (otpRecord.CodeHash != HashOtp(verifyOtpInput.Code)) // Compare against stored hash
        {
            otpRecord.AttemptCount++;
            int attemptsLeft = 5 - otpRecord.AttemptCount;
            _dbContext.OtpCodes.Update(otpRecord);
            await _dbContext.SaveChangesAsync();

            if (otpRecord.AttemptCount >= 5)
                return new VerifyOtpOutputDto { Success = false, Message = "Maximum OTP verification attempts reached. OTP locked." };// (false, "Maximum OTP verification attempts reached. OTP locked.");

            return new VerifyOtpOutputDto { Success = false, Message = $"Incorrect OTP. You have {attemptsLeft} attempts left before lock." };// (false, $"Incorrect OTP. You have {attemptsLeft} attempts left before lock.");
        }

        // Correct OTP
        otpRecord.IsUsed = true;
        _dbContext.OtpCodes.Update(otpRecord);

        user.AccountStatus = AccountStatus.Active;
        user.EmailConfirmed = true;
        await _userManager.UpdateAsync(user);

        // Provision Student profile (idempotent) so the user can start quizzes.
        var existingStudent = await _dbContext.Students
            .FirstOrDefaultAsync(s => s.UserId == user.Id);
        if (existingStudent == null)
        {
            await _dbContext.Students.AddAsync(new Student
            {
                Id = Guid.NewGuid(),
                UserId = user.Id
            });
        }

        await _dbContext.SaveChangesAsync();

        return new VerifyOtpOutputDto { Success = true,Message= "OTP verified successfully. User is now active." };// (true, "OTP verified successfully. User is now active.");
    }

    public async Task<GenerateOtpOutputDto> GenerateAndSendOtpAsync(GenerateOtpInputDto generateOtpInput)
    {
        var user = await _userManager.FindByEmailAsync(generateOtpInput.Email);
        if (user == null)
            return new GenerateOtpOutputDto { Success = false, Message = "User not found.", GeneratedOtp = null };  // (false, "User not found.", null);

        // 1. IP Rate Limiting (3 per hour)
        string ipKey = $"OTP_IP_{generateOtpInput.IpAddress}";
        if (!string.IsNullOrEmpty(generateOtpInput.IpAddress))
        {
            var ipCount = await _memoryCache.GetOrCreateAsync(ipKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return 0;
            });

            if (ipCount >= 3)
                return new GenerateOtpOutputDto { Success = false, Message = "Rate limit exceeded for this IP. Try again later.", GeneratedOtp = null };  //(false, "Rate limit exceeded for this IP. Try again later.", null);
        }//set otp and get otp

        // 2. Email Rate Limiting (3 per hour) via DB
        var timeThreshold = DateTime.UtcNow.AddHours(-1);
        var emailOtpCount = await _dbContext.OtpCodes
            .CountAsync(o => o.Email == generateOtpInput.Email && o.CreatedAt >= timeThreshold);

        if (emailOtpCount >= 3)
            return new GenerateOtpOutputDto { Success = false, Message = "Rate limit exceeded for this Email. Max 3 OTPs per hour.", GeneratedOtp = null }; //(false, "Rate limit exceeded for this Email. Max 3 OTPs per hour.", null);

        // Update Cache Count if IP exists
        if (!string.IsNullOrEmpty(generateOtpInput.IpAddress))
        {
            var currentCount = _memoryCache.Get<int>(ipKey);
            _memoryCache.Set(ipKey, currentCount + 1, TimeSpan.FromHours(1));
        }

        //Generate 6 - digit cryptographically secure OTP
       var randomCode = RandomNumberGenerator.GetInt32(100000, 999999).ToString();



        var newOtp = new OtpCode
        {
            Email = generateOtpInput.Email,
            CodeHash = HashOtp(randomCode), // Store SHA-256 hash, never plaintext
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

        // Deliver OTP out-of-band via email. Never return the plaintext code over HTTP.
        try
        {
            await _emailSender.SendEmailAsync(
                generateOtpInput.Email,
                "Your ExamSystem OTP Code",
                $"Your OTP code is: {randomCode}. It expires in 10 minutes.",
                isHtml: false);

            _logger.LogInformation(
                "OTP email sent to {Email}",
                generateOtpInput.Email);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Failed to send OTP email to {Email}",
                generateOtpInput.Email);
        }

        return new GenerateOtpOutputDto { Success = true, Message = "OTP generated successfully.", GeneratedOtp = null }; // OTP must be delivered out-of-band (e.g. email); never return it over HTTP
    }

    private static string HashOtp(string code)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(code));
        return Convert.ToBase64String(hashedBytes);
    }
}
