using ExamSystem.Application.Interfaces.Exams;
using ExamSystem.Domain.Entities.Exams;
using ExamSystem.Infrastructure.Persistence.Context;

namespace ExamSystem.Infrastructure.Repositories;

public class ExamRepo : GenericRepository<Exam , Guid>, IExamRepository
{
    public ExamRepo(AppDBcontext context) : base(context)
    {

    }

    public Task<List<Exam>> GetActiveExams()
    {
        throw new NotImplementedException();
    }
}
