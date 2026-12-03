namespace Examcore.BusinessLogic.Models;

public sealed class Examination
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public DateTime? AvailableFromUtc { get; set; }
    public DateTime? AvailableUntilUtc { get; set; }
    public ExaminationStatus Status { get; set; } = ExaminationStatus.Draft;
    public List<int> QuestionIds { get; set; } = [];
}
