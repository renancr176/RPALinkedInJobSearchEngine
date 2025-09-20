using Data.DbContexts.MainContext.Entities;
using Data.DbContexts.MainContext.Interfaces.Repositories;

namespace Data.DbContexts.MainContext.Repositories;

public class QuestionResponseRepository : MainRepository<QuestionResponse>, IQuestionResponseRepository
{
    public QuestionResponseRepository(MainDbContext context) : base(context)
    {
    }
}