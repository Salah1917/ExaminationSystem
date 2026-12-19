using ExamSystem.Application;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.API.Filters;
using ExamSystem.API.Middleware;
using ExamSystem.Infrastructure;
using ExamSystem.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Structured logging is provided by the built-in Microsoft.Extensions.Logging
// pipeline. Callers must use message templates (named parameters) and never
// interpolate secrets, passwords, OTPs, or tokens into log messages.

// Add services to the container.

builder.Services.AddScoped<AttemptDeadlineEnforcementFilter>();
builder.Services.AddControllers(options =>
{
    options.Filters.AddService<AttemptDeadlineEnforcementFilter>();
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Infrastructure Layer DependencyInjections
//builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection")!);
builder.Services.AddInfrastructure(builder.Configuration);
var jwtSection = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSection["SecretKey"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

        ValidateIssuer = true,
        ValidIssuer = jwtSection["Issuer"],

        ValidateAudience = true,
        ValidAudience = jwtSection["Audience"],

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});


// Application Layer DependencyInjections
builder.Services.AddApplication();
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- Platform hardening middleware (ordered deliberately) ---
// 1. CorrelationIdMiddleware: traces every request end-to-end (outermost).
// 2. ExceptionHandlingMiddleware: converts unhandled errors to safe ApiResponse envelopes.
// 3. ContentTypeMiddleware: rejects non-JSON write bodies with 415.
// 4. RateLimitingMiddleware: throttles auth endpoints (10 req/min per IP).
app.UsePlatformHardening();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
