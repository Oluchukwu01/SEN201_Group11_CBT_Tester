using Examcore.BusinessLogic.Models;

namespace Examcore.BusinessLogic.Interfaces.Repositories;

public interface IResultRepository
{
    int Save(Result result);
    Result? GetByAttemptId(int attemptId);
    IReadOnlyList<Result> GetByStudentId(int studentId);
    IReadOnlyList<Result> GetAll();
}
