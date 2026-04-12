using ExamSystem.Application.DTOs.Auth;
using ExamSystem.Application.Common.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.IdentityFeatures.Login.Commands
{
    public record LoginCommand(string Email, string Password) : IRequest<ApiResponse<LoginResultDto>>; 


}
