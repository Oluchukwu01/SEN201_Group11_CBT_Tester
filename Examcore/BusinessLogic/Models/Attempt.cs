namespace Examcore.BusinessLogic.Models;

public sealed class Attempt
{
    public int Id { get; set; }
    public int ExaminationId { get; set; }
    public int StudentId { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }
    public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;
    public Dictionary<int, string> Answers { get; set; } = [];
}
