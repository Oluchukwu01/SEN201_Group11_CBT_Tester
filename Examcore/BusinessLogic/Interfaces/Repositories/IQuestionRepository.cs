using Examcore.BusinessLogic.Models;

namespace Examcore.BusinessLogic.Interfaces.Repositories;

public interface IQuestionRepository
{
    int Create(Question question);
    Question? GetById(int id);
    IReadOnlyList<Question> GetAll();
    void Update(Question question);
    void Delete(int id);
}
