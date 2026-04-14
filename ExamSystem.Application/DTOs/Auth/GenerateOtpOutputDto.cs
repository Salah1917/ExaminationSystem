using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.DTOs.Auth
{
    public class GenerateOtpOutputDto
    {
        //bool Success, string Message, string? GeneratedOtp
        public bool Success { get; set; }
        public string Message { get; set; }
        public string? GeneratedOtp { get; set; }

    }
}
