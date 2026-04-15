using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Diplomas.Query
{
    public record GetDiplomaByIdQuery(Guid Id) : IRequest<ApiResponse<DiplomaDto>>;


}
