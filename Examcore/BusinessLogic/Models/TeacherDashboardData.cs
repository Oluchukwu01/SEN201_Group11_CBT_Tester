namespace Examcore.BusinessLogic.Models;

public sealed class TeacherDashboardData
{
    public int TotalStudents { get; init; }
    public int TotalExaminations { get; init; }
    public int TotalQuestions { get; init; }
    public int ActiveExaminations { get; init; }
    public IReadOnlyList<Examination> RecentExaminations { get; init; } = [];
}
