namespace Examcore.BusinessLogic.Models;

public sealed class StudentResultSummary
{
    public string ExaminationTitle { get; init; } = string.Empty;
    public decimal Score { get; init; }
    public decimal MaximumScore { get; init; }
    public DateTime GradedAtUtc { get; init; }
}
