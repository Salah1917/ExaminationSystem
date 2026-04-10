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
        public Guid DiplomaId { get; set; }
        public DateTime EnrolledAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public AppUser? Student { get; set; }
        public Diploma? Diploma { get; set; }
    }
}
