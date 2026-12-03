namespace Examcore.BusinessLogic.Models;

public sealed class Question
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public List<string> Options { get; set; } = [];
    public string CorrectAnswer { get; set; } = string.Empty;
    public decimal Points { get; set; } = 1m;
}
