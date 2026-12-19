using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Domain.Enums;
using ExamSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ExamSystem.Infrastructure.Services.Auth;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> IsEmailExistsAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user != null;
    }

    public async Task<(bool Success, IEnumerable<string> Errors)> CreateUserAsync(
        string email,
        string password,
        string fullName)
    {
        var user = new ApplicationUser
        {
            Email = email,
            UserName = email,
            FullName = fullName,
            AccountStatus = AccountStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);

        return (
            result.Succeeded,
            result.Errors.Select(e => e.Description)
        );
    }

    public async Task<UserAuthDto?> FindByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return null;

        return new UserAuthDto
        {
            Id = user.Id,
            Email = user.Email,
            EmailConfirmed = user.EmailConfirmed,
            IsDeleted = user.IsDeleted,
            AccessFailedCount = user.AccessFailedCount,
            LockoutEnd = user.LockoutEnd,
            AccountStatus = user.AccountStatus
        };
    }

    public async Task<UserAuthDto?> FindByIdAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return null;

        return new UserAuthDto
        {
            Id = user.Id,
            Email = user.Email,
            EmailConfirmed = user.EmailConfirmed,
            IsDeleted = user.IsDeleted,
            AccessFailedCount = user.AccessFailedCount,
            LockoutEnd = user.LockoutEnd,
            AccountStatus = user.AccountStatus
        };
    }

    public async Task<bool> CheckPasswordAsync(string email , string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return false;

        return await _userManager.CheckPasswordAsync(user, password);
    }

    public async Task<bool> IsLockedOutAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return false;
        return await _userManager.IsLockedOutAsync(user);
    }

    public async Task<int> IncrementFailedCountAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return 0;

        await _userManager.AccessFailedAsync(user);

        return user.AccessFailedCount;
    }

    public async Task ResetAccessFailedCountAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return;

        await _userManager.ResetAccessFailedCountAsync(user);
    }

    public async Task LockUserFor15MinutesAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return;
        
        user.LockoutEnabled = true;
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddMinutes(15));
    }

    public async Task<IList<string>> GetRolesAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return new List<string>();

        return await _userManager.GetRolesAsync(user);
    }

    public async Task UpdateUserAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return;

        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
    }

    public async Task<(bool Success, IEnumerable<string> Errors)> UpdatePasswordAsync(string email, string newPassword)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return (false, new List<string> { "User not found." });
        }

        var removeResult = await _userManager.RemovePasswordAsync(user);
        if (!removeResult.Succeeded)
        {
            return (false, removeResult.Errors.Select(e => e.Description));
        }

        var addResult = await _userManager.AddPasswordAsync(user, newPassword);
        if (!addResult.Succeeded)
        {
            return (false, addResult.Errors.Select(e => e.Description));
        }

        return (true, Enumerable.Empty<string>());
    }

    public async Task<bool> InvalidateUserSessionsAsync(Guid userId)
    {
        // This should be implemented in the PasswordResetService or similar, but for now, just return true.
        // You may want to move the logic from PasswordResetService here if you want to centralize session invalidation.
        return await Task.FromResult(true);
    }
}
