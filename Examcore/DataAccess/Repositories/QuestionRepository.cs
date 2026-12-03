using System.Text.Json;
using Examcore.BusinessLogic.Interfaces.Repositories;
using Examcore.BusinessLogic.Models;
using Microsoft.Data.Sqlite;

namespace Examcore.DataAccess.Repositories;

public sealed class QuestionRepository : RepositoryBase, IQuestionRepository
{
    public QuestionRepository(SqliteConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public int Create(Question question)
    {
        ArgumentNullException.ThrowIfNull(question);
        return Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO questions (text, type, options_json, correct_answer, points)
                VALUES (@text, @type, @options, @answer, @points);
                SELECT last_insert_rowid();
                """;
            AddQuestionParameters(command, question);
            return Convert.ToInt32(command.ExecuteScalar());
        });
    }

    public Question? GetById(int id) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = SelectQuestions + " WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id);
        using SqliteDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapQuestion(reader) : null;
    });

    public IReadOnlyList<Question> GetAll() => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = SelectQuestions + " ORDER BY id;";
        using SqliteDataReader reader = command.ExecuteReader();
        var questions = new List<Question>();
        while (reader.Read())
        {
            questions.Add(MapQuestion(reader));
        }

        return questions;
    });

    public void Update(Question question)
    {
        ArgumentNullException.ThrowIfNull(question);
        Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                UPDATE questions
                SET text = @text, type = @type, options_json = @options,
                    correct_answer = @answer, points = @points
                WHERE id = @id;
                """;
            AddQuestionParameters(command, question);
            command.Parameters.AddWithValue("@id", question.Id);
            if (command.ExecuteNonQuery() == 0)
            {
                throw new KeyNotFoundException($"Question {question.Id} does not exist.");
            }
        });
    }

    public void Delete(int id) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM questions WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id);
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Question {id} does not exist.");
        }
    });

    private const string SelectQuestions = """
        SELECT id, text, type, options_json, correct_answer, points
        FROM questions
        """;

    private static void AddQuestionParameters(SqliteCommand command, Question question)
    {
        command.Parameters.AddWithValue("@text", question.Text);
        command.Parameters.AddWithValue("@type", question.Type.ToString());
        command.Parameters.AddWithValue("@options", JsonSerializer.Serialize(question.Options));
        command.Parameters.AddWithValue("@answer", question.CorrectAnswer);
        command.Parameters.AddWithValue("@points", Convert.ToDouble(question.Points));
    }

    private static Question MapQuestion(SqliteDataReader reader)
    {
        string type = reader.GetString(2);
        if (!Enum.TryParse(type, out QuestionType questionType))
        {
            throw new InvalidDataException($"Unknown question type '{type}' in the database.");
        }

        return new Question
        {
            Id = reader.GetInt32(0),
            Text = reader.GetString(1),
            Type = questionType,
            Options = JsonSerializer.Deserialize<List<string>>(reader.GetString(3)) ?? [],
            CorrectAnswer = reader.GetString(4),
            Points = Convert.ToDecimal(reader.GetDouble(5))
        };
    }
}