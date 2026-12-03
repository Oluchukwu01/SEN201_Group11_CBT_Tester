using System.Globalization;
using Examcore.BusinessLogic.Interfaces.Repositories;
using Examcore.BusinessLogic.Models;
using Microsoft.Data.Sqlite;

namespace Examcore.DataAccess.Repositories;

public sealed class AttemptRepository : RepositoryBase, IAttemptRepository
{
    public AttemptRepository(SqliteConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public int Create(Attempt attempt)
    {
        ArgumentNullException.ThrowIfNull(attempt);
        return Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO attempts (examination_id, student_id, started_at_utc, submitted_at_utc, status)
                VALUES (@examinationId, @studentId, @startedAt, @submittedAt, @status);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("@examinationId", attempt.ExaminationId);
            command.Parameters.AddWithValue("@studentId", attempt.StudentId);
            command.Parameters.AddWithValue("@startedAt", FormatDate(attempt.StartedAtUtc));
            command.Parameters.AddWithValue("@submittedAt", FormatDate(attempt.SubmittedAtUtc));
            command.Parameters.AddWithValue("@status", attempt.Status.ToString());
            return Convert.ToInt32(command.ExecuteScalar());
        });
    }

    public Attempt? GetById(int id) => Execute(connection => ReadById(connection, id));

    public IReadOnlyList<Attempt> GetByStudentId(int studentId) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = SelectAttempts + " WHERE student_id = @studentId ORDER BY started_at_utc DESC;";
        command.Parameters.AddWithValue("@studentId", studentId);
        var attempts = new List<Attempt>();
        using (SqliteDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                attempts.Add(MapAttempt(reader));
            }
        }

        foreach (Attempt attempt in attempts)
        {
            LoadAnswers(connection, attempt);
        }

        return attempts;
    });

    public void SaveAnswer(int attemptId, int questionId, string answer)
    {
        ArgumentNullException.ThrowIfNull(answer);
        Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO attempt_answers (attempt_id, question_id, answer)
                SELECT @attemptId, @questionId, @answer
                WHERE EXISTS (SELECT 1 FROM attempts WHERE id = @attemptId AND status = 'InProgress')
                ON CONFLICT (attempt_id, question_id) DO UPDATE SET answer = excluded.answer;
                """;
            command.Parameters.AddWithValue("@attemptId", attemptId);
            command.Parameters.AddWithValue("@questionId", questionId);
            command.Parameters.AddWithValue("@answer", answer);
            if (command.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException("The attempt was not found or has already been submitted.");
            }
        });
    }

    public bool Submit(int attemptId, DateTime submittedAtUtc, bool automatic) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            UPDATE attempts
            SET submitted_at_utc = @submittedAt, status = @status
            WHERE id = @id AND status = 'InProgress';
            """;
        command.Parameters.AddWithValue("@submittedAt", FormatDate(submittedAtUtc));
        command.Parameters.AddWithValue("@status", automatic ? AttemptStatus.AutoSubmitted.ToString() : AttemptStatus.Submitted.ToString());
        command.Parameters.AddWithValue("@id", attemptId);
        return command.ExecuteNonQuery() == 1;
    });

    private static Attempt? ReadById(SqliteConnection connection, int id)
    {
        Attempt? attempt;
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = SelectAttempts + " WHERE id = @id;";
            command.Parameters.AddWithValue("@id", id);
            using SqliteDataReader reader = command.ExecuteReader();
            attempt = reader.Read() ? MapAttempt(reader) : null;
        }

        if (attempt is not null)
        {
            LoadAnswers(connection, attempt);
        }

        return attempt;
    }

    private const string SelectAttempts = """
        SELECT id, examination_id, student_id, started_at_utc, submitted_at_utc, status
        FROM attempts
        """;

    private static Attempt MapAttempt(SqliteDataReader reader)
    {
        string status = reader.GetString(5);
        if (!Enum.TryParse(status, out AttemptStatus attemptStatus))
        {
            throw new InvalidDataException($"Unknown attempt status '{status}' in the database.");
        }

        return new Attempt
        {
            Id = reader.GetInt32(0),
            ExaminationId = reader.GetInt32(1),
            StudentId = reader.GetInt32(2),
            StartedAtUtc = DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            SubmittedAtUtc = reader.IsDBNull(4)
                ? null
                : DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            Status = attemptStatus
        };
    }

    private static void LoadAnswers(SqliteConnection connection, Attempt attempt)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT question_id, answer FROM attempt_answers WHERE attempt_id = @id;";
        command.Parameters.AddWithValue("@id", attempt.Id);
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            attempt.Answers.Add(reader.GetInt32(0), reader.GetString(1));
        }
    }

    private static object FormatDate(DateTime? date) =>
        date.HasValue
            ? date.Value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture)
            : DBNull.Value;
}
