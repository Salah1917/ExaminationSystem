using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Application.Interfaces.Caching;
using ExamSystem.Application.Interfaces.Diplomas;
using ExamSystem.Application.Interfaces.Email;
using ExamSystem.Application.Interfaces.Exams;
using ExamSystem.Infrastructure.Identity;
using ExamSystem.Infrastructure.Persistence.Context;
using ExamSystem.Infrastructure.Persistence.UnitOfWork;
using ExamSystem.Infrastructure.Repositories;
using ExamSystem.Infrastructure.Services.Auth;
using ExamSystem.Infrastructure.Services.Caching;
using ExamSystem.Infrastructure.Services.Email;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ExamSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        //  DbContext
        services.AddDbContext<AppDBcontext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        //  Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        //  Generic Repository
        services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));

        //  Identity
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
        {
            options.User.RequireUniqueEmail = true;

            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
        })
        .AddEntityFrameworkStores<AppDBcontext>()
        .AddDefaultTokenProviders();

        //  Services
        services.AddMemoryCache();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPasswordResetService, PasswordResetService>();
        services.AddScoped<ICacheService, MemoryCacheService>();

        //  Email sender: NoOp for dev (default), Smtp when configured
        var emailSection = configuration.GetSection("Email");
        var emailProvider = emailSection["Provider"] ?? "NoOp";
        var smtpSection = configuration.GetSection("Email:Smtp");

        if (string.Equals(emailProvider, "Smtp", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IEmailSender>(sp => new SmtpEmailSender(
                smtpSection["Host"] ?? string.Empty,
                int.TryParse(smtpSection["Port"], out var port) ? port : 587,
                smtpSection["Username"] ?? string.Empty,
                smtpSection["Password"] ?? string.Empty,
                smtpSection["FromEmail"] ?? string.Empty,
                smtpSection["FromName"] ?? "ExamSystem",
                bool.TryParse(smtpSection["UseSsl"], out var useSsl) && useSsl,
                sp.GetRequiredService<ILogger<SmtpEmailSender>>()));
        }
        else
        {
            services.AddScoped<IEmailSender, NoOpEmailSender>();
        }

        //  Repositories
        services.AddScoped<IExamRepository, ExamRepo>();
        services.AddScoped<IDiplomaRepository, DiplomaRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        

        return services;
    }
}