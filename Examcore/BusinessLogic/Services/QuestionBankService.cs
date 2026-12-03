using Examcore.BusinessLogic.Interfaces.Repositories;
using Examcore.BusinessLogic.Models;

namespace Examcore.BusinessLogic.Services;

public sealed class QuestionBankService
{
    private const int RequiredOptionCount = 4;
    private readonly IQuestionRepository _questionRepository;

    public QuestionBankService(IQuestionRepository questionRepository)
    {
        _questionRepository = questionRepository;
    }

    public IReadOnlyList<Question> GetAllQuestions() => _questionRepository.GetAll();

    public Question SaveMultipleChoiceQuestion(
        int? questionId,
        string text,
        IReadOnlyList<string> options,
        string correctAnswer,
        decimal points = 1m)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(correctAnswer);
        if (points <= 0 || points > 1000)
        {
            throw new ArgumentOutOfRangeException(nameof(points), "Points must be greater than 0 and no more than 1,000.");
        }

        string questionText = text.Trim();
        string[] cleanedOptions = options.Select(option => option?.Trim() ?? string.Empty).ToArray();
        if (cleanedOptions.Length != RequiredOptionCount || cleanedOptions.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Enter all four answer options.");
        }

        if (cleanedOptions.Distinct(StringComparer.OrdinalIgnoreCase).Count() != RequiredOptionCount)
        {
            throw new ArgumentException("Each answer option must be different.");
        }

        string answer = correctAnswer.Trim();
        if (!cleanedOptions.Contains(answer, StringComparer.Ordinal))
        {
            throw new ArgumentException("Select the correct answer from one of the four options.");
        }

        Question question = questionId.HasValue
            ? _questionRepository.GetById(questionId.Value) ??
              throw new KeyNotFoundException($"Question {questionId.Value} was not found.")
            : new Question();

        question.Text = questionText;
        question.Type = QuestionType.MultipleChoice;
        question.Options = cleanedOptions.ToList();
        question.CorrectAnswer = answer;
        question.Points = points;

        if (questionId.HasValue)
        {
            _questionRepository.Update(question);
        }
        else
        {
            question.Id = _questionRepository.Create(question);
        }

        return question;
    }

    public void DeleteQuestion(int questionId)
    {
        if (questionId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(questionId), "Choose a saved question to delete.");
        }

        _questionRepository.Delete(questionId);
    }
}
