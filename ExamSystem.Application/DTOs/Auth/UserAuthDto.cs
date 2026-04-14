using ExamSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.DTOs.Auth
{
    public class UserAuthDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = default!;
        public bool EmailConfirmed { get; set; }
        public bool IsDeleted { get; set; }
        public int AccessFailedCount { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }
}
