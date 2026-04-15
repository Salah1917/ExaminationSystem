using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.DTOs.Diplomas
{
    public class CreateDiplomaRequestDto
    {
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
    }
}
