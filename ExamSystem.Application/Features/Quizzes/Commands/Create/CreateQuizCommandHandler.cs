using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Diplomas;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Quizzes.Commands.Create
{
    public class CreateQuizCommandHandler : IRequestHandler<CreateQuizCommand, ApiResponse<Guid>>
    {
        private readonly IGenericRepository<Quiz , Guid> _quizRepo;
        private readonly IGenericRepository<Diploma , Guid> _diplomaRepo;
        private readonly IUnitOfWork _unitOfWork;

        public CreateQuizCommandHandler(IGenericRepository<Quiz, Guid> quizRepo, IGenericRepository<Diploma, Guid> diplomaRepo, IUnitOfWork unitOfWork)
        {
            _quizRepo = quizRepo;
            _diplomaRepo = diplomaRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<Guid>> Handle(CreateQuizCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;
            var diplomaExists = await _diplomaRepo
                .GetQueryable()
                .AnyAsync(d => d.Id == dto.DiplomaId, cancellationToken);
            if (!diplomaExists)
            {
                return ResponseFactory.Failure<Guid>("404", "Diploma not found");
            }
            var quiz = new Quiz
            {
                Id = Guid.NewGuid(),
                DiplomaId = dto.DiplomaId,
                Title = dto.Title,
                DurationMinutes = dto.DurationMinutes,
                PassScore = dto.PassScore??60m,
                MaxAttempts = dto.MaxAttempts,
                Status = QuizStatus.Draft,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            await _quizRepo.AddAsync(quiz);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ResponseFactory.Success(quiz.Id, "Quiz Ceated successfully");
            
        }
    }
}
