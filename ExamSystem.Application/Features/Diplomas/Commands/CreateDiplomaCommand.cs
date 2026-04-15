using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Diplomas.Commands
{
    public record CreateDiplomaCommand(string Title , string? Description) : IRequest<ApiResponse<DiplomaDto>>;
    
}
