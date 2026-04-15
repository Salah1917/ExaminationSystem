using ExamSystem.Application.Common.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Diplomas.Commands
{
    public record DeleteDiplomaCommand(Guid id) : IRequest<ApiResponse<string>>;
}
