using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.DTOs.Auth
{
    public class GenerateOtpInputDto
    {
        //string email, string? ipAddress
        public string Email { get; set; }
        public string? IpAddress { get; set; }
    }
}
