namespace Examcore.BusinessLogic.Models;

public sealed class Result
{
    public int Id { get; set; }
    public int AttemptId { get; set; }
    public int StudentId { get; set; }
    public int ExaminationId { get; set; }
    public decimal Score { get; set; }
    public decimal MaximumScore { get; set; }
    public DateTime GradedAtUtc { get; set; }
}
