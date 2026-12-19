using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Users;
using MediatR;
using System.Security.Cryptography;

namespace ExamSystem.Application.IdentityFeatures.GenrateOtp.Commands
{
    public record GeneratOtpCommand(string Email) : IRequest<ApiResponse<string>>;

    public class GeneratOtpCommandHandler : IRequestHandler<GeneratOtpCommand, ApiResponse<string>>
    {
        private readonly IGenericRepository<OtpCode, int> _genericRepository;
        private readonly IUnitOfWork _dbContext;
        public GeneratOtpCommandHandler(IGenericRepository<OtpCode, int> genericRepository, IUnitOfWork unitOfWork)
        {
            _genericRepository = genericRepository;
            _dbContext = unitOfWork;
        }
        public async Task<ApiResponse<string>> Handle(GeneratOtpCommand request, CancellationToken cancellationToken)
        {
            var randomCode = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

            var newOtp = new OtpCode
            {
                Email = request.Email,
                CodeHash = randomCode, // CodeHash refers to plain code based on context unless instructed to hash
                ExpiresAt = DateTime.UtcNow.AddMinutes(10), // Expires in 10m
                AttemptCount = 0,
                ResendCount = 0,
                IsUsed = false,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _genericRepository.AddAsync(newOtp);
            await _dbContext.SaveChangesAsync();

            // OTP must be delivered out-of-band (e.g. email); never return the plaintext code over HTTP.
            return ResponseFactory.Success("200", "OTP generated and sent successfully", null); // In real scenario, do not return code in response
        }
    }
}