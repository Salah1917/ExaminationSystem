using ExamSystem.Domain.Entities.Exams;

namespace ExamSystem.Application.Interfaces.Exams;

public interface IExamRepository:IGenericRepository<Exam>
{
    Task<List<Exam>> GetActiveExams();
}
