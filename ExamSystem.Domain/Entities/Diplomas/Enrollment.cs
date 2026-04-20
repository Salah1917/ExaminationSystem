using ExamSystem.Domain.Entities.Students;
using ExamSystem.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Domain.Entities.Diplomas
{
    public class Enrollment
    {
        public int Id { get; set; }
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = default!;
        public Guid DiplomaId { get; set; }
        public decimal Progress { get; set; } = 0m;
        public DateTime EnrolledAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public Diploma? Diploma { get; set; }

    }
}
