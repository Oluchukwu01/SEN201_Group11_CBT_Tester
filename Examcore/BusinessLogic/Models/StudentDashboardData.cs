namespace Examcore.BusinessLogic.Models;

public sealed class StudentDashboardData
{
    public IReadOnlyList<Examination> AvailableExaminations { get; init; } = [];
    public int OngoingExaminations { get; init; }
    public int CompletedExaminations { get; init; }
    public IReadOnlyList<StudentResultSummary> RecentResults { get; init; } = [];
}
