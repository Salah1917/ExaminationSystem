using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Quizzes;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Quizzes.Commands.Update
{
    public class UpdateQuizCommandHandler : IRequestHandler<UpdateQuizCommand, ApiResponse<bool>>
    {
        private readonly IGenericRepository<Quiz , Guid> _quizRepo;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateQuizCommandHandler(IGenericRepository<Quiz, Guid> quizRepo, IUnitOfWork unitOfWork)
        {
            _quizRepo = quizRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<bool>> Handle(UpdateQuizCommand request, CancellationToken cancellationToken)
        {
            var dto = request.UpdateQuizDto;
            var quiz = await _quizRepo
         .GetQueryable()
         .FirstOrDefaultAsync(q => q.Id == dto.Id, cancellationToken);

            if (quiz == null)
                return ResponseFactory.Failure<bool>("404", "Quiz not found");

            quiz.Title = dto.Title;
            quiz.DurationMinutes = dto.Duration;
            quiz.PassScore = dto.PassScore??60m ;
            quiz.MaxAttempts = dto.MaxAttempts;
            quiz.UpdatedAt = DateTime.UtcNow;
            await _quizRepo.UpdateAsync(quiz);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ResponseFactory.Success(true, "Quiz updated successfully");
        }
    }

}
