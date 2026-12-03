using Examcore.BusinessLogic.Interfaces.Repositories;
using Examcore.BusinessLogic.Models;

namespace Examcore.BusinessLogic.Services;

public sealed class StudentDashboardService
{
    private readonly IExaminationRepository _examinationRepository;
    private readonly IAttemptRepository _attemptRepository;
    private readonly IResultRepository _resultRepository;

    public StudentDashboardService(
        IExaminationRepository examinationRepository,
        IAttemptRepository attemptRepository,
        IResultRepository resultRepository)
    {
        _examinationRepository = examinationRepository;
        _attemptRepository = attemptRepository;
        _resultRepository = resultRepository;
    }

    public StudentDashboardData GetDashboard(int studentId, DateTime? nowUtc = null)
    {
        DateTime now = (nowUtc ?? DateTime.UtcNow).ToUniversalTime();
        IReadOnlyList<Examination> examinations = _examinationRepository.GetAll();
        IReadOnlyList<Attempt> attempts = _attemptRepository.GetByStudentId(studentId);
        IReadOnlyList<Result> results = _resultRepository.GetByStudentId(studentId);

        List<Examination> available = examinations.Where(examination =>
                examination.Status == ExaminationStatus.Published &&
                (!examination.AvailableFromUtc.HasValue || examination.AvailableFromUtc.Value <= now) &&
                (!examination.AvailableUntilUtc.HasValue || examination.AvailableUntilUtc.Value >= now))
            .OrderBy(examination => examination.AvailableUntilUtc ?? DateTime.MaxValue)
            .ThenBy(examination => examination.Title)
            .ToList();

        var completedExaminationIds = attempts
            .Where(attempt => attempt.Status is AttemptStatus.Submitted or AttemptStatus.AutoSubmitted)
            .Select(attempt => attempt.ExaminationId)
            .ToHashSet();

        Dictionary<int, string> examinationTitles = examinations.ToDictionary(examination => examination.Id, examination => examination.Title);
        List<StudentResultSummary> recentResults = results
            .OrderByDescending(result => result.GradedAtUtc)
            .Take(5)
            .Select(result => new StudentResultSummary
            {
                ExaminationTitle = examinationTitles.TryGetValue(result.ExaminationId, out string? title)
                    ? title
                    : "Examination",
                Score = result.Score,
                MaximumScore = result.MaximumScore,
                GradedAtUtc = result.GradedAtUtc
            })
            .ToList();

        return new StudentDashboardData
        {
            AvailableExaminations = available,
            OngoingExaminations = attempts.Count(attempt => attempt.Status == AttemptStatus.InProgress),
            CompletedExaminations = completedExaminationIds.Count,
            RecentResults = recentResults
        };
    }
}
