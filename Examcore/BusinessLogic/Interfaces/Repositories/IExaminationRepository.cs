using Examcore.BusinessLogic.Models;

namespace Examcore.BusinessLogic.Interfaces.Repositories;

public interface IExaminationRepository
{
    int Create(Examination examination);
    Examination? GetById(int id);
    IReadOnlyList<Examination> GetAll();
    IReadOnlyList<Examination> GetByTeacherId(int teacherId);
    void Update(Examination examination);
    void AddQuestion(int examinationId, int questionId, int position);
    void RemoveQuestion(int examinationId, int questionId);
    void Delete(int id);
}
