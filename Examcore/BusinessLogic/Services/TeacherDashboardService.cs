using Examcore.BusinessLogic.Interfaces.Repositories;
using Examcore.BusinessLogic.Models;

namespace Examcore.BusinessLogic.Services;

public sealed class TeacherDashboardService
{
    private readonly IUserRepository _userRepository;
    private readonly IExaminationRepository _examinationRepository;
    private readonly IQuestionRepository _questionRepository;

    public TeacherDashboardService(
        IUserRepository userRepository,
        IExaminationRepository examinationRepository,
        IQuestionRepository questionRepository)
    {
        _userRepository = userRepository;
        _examinationRepository = examinationRepository;
        _questionRepository = questionRepository;
    }

    public TeacherDashboardData GetDashboard(int teacherId, DateTime? nowUtc = null)
    {
        DateTime now = (nowUtc ?? DateTime.UtcNow).ToUniversalTime();
        IReadOnlyList<User> users = _userRepository.GetAll();
        IReadOnlyList<Examination> examinations = _examinationRepository.GetByTeacherId(teacherId);

        int activeExaminations = examinations.Count(examination =>
            examination.Status == ExaminationStatus.Published &&
            (!examination.AvailableFromUtc.HasValue || examination.AvailableFromUtc.Value <= now) &&
            (!examination.AvailableUntilUtc.HasValue || examination.AvailableUntilUtc.Value >= now));

        return new TeacherDashboardData
        {
            TotalStudents = users.Count(user => user.Role == UserRole.Student),
            TotalExaminations = examinations.Count,
            TotalQuestions = _questionRepository.GetAll().Count,
            ActiveExaminations = activeExaminations,
            RecentExaminations = examinations.OrderByDescending(examination => examination.Id).Take(5).ToList()
        };
    }
}
