using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.DTOs.Auth
{
    public class VerifyOtpInputDto
    {
        public string Email { get; set; }
        public string Code { get; set; }

    }
}
