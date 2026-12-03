using Examcore.BusinessLogic.Models;

namespace Examcore.BusinessLogic.Interfaces.Repositories;

public interface IAttemptRepository
{
    int Create(Attempt attempt);
    Attempt? GetById(int id);
    IReadOnlyList<Attempt> GetByStudentId(int studentId);
    void SaveAnswer(int attemptId, int questionId, string answer);
    bool Submit(int attemptId, DateTime submittedAtUtc, bool automatic);
}
