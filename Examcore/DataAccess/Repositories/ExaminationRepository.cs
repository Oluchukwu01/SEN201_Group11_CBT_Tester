using System.Globalization;
using Examcore.BusinessLogic.Interfaces.Repositories;
using Examcore.BusinessLogic.Models;
using Microsoft.Data.Sqlite;

namespace Examcore.DataAccess.Repositories;

public sealed class ExaminationRepository : RepositoryBase, IExaminationRepository
{
    public ExaminationRepository(SqliteConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public int Create(Examination examination)
    {
        ArgumentNullException.ThrowIfNull(examination);
        return Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO examinations
                    (teacher_id, title, description, duration_minutes, available_from_utc, available_until_utc, status)
                VALUES (@teacherId, @title, @description, @duration, @availableFrom, @availableUntil, @status);
                SELECT last_insert_rowid();
                """;
            AddExaminationParameters(command, examination);
            return Convert.ToInt32(command.ExecuteScalar());
        });
    }

    public Examination? GetById(int id) => Execute(connection => ReadById(connection, id));

    public IReadOnlyList<Examination> GetAll() => GetMany("", null);

    public IReadOnlyList<Examination> GetByTeacherId(int teacherId) => GetMany("WHERE teacher_id = @teacherId", teacherId);

    public void Update(Examination examination)
    {
        ArgumentNullException.ThrowIfNull(examination);
        Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                UPDATE examinations
                SET teacher_id = @teacherId, title = @title, description = @description,
                    duration_minutes = @duration, available_from_utc = @availableFrom,
                    available_until_utc = @availableUntil, status = @status
                WHERE id = @id;
                """;
            AddExaminationParameters(command, examination);
            command.Parameters.AddWithValue("@id", examination.Id);
            if (command.ExecuteNonQuery() == 0)
            {
                throw new KeyNotFoundException($"Examination {examination.Id} does not exist.");
            }
        });
    }

    public void AddQuestion(int examinationId, int questionId, int position) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO examination_questions (examination_id, question_id, position)
            VALUES (@examinationId, @questionId, @position);
            """;
        command.Parameters.AddWithValue("@examinationId", examinationId);
        command.Parameters.AddWithValue("@questionId", questionId);
        command.Parameters.AddWithValue("@position", position);
        command.ExecuteNonQuery();
    });

    public void RemoveQuestion(int examinationId, int questionId) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            DELETE FROM examination_questions
            WHERE examination_id = @examinationId AND question_id = @questionId;
            """;
        command.Parameters.AddWithValue("@examinationId", examinationId);
        command.Parameters.AddWithValue("@questionId", questionId);
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("The question is not assigned to that examination.");
        }
    });

    public void Delete(int id) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM examinations WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id);
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Examination {id} does not exist.");
        }
    });

    private IReadOnlyList<Examination> GetMany(string filter, int? teacherId) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = SelectExaminations + $" {filter} ORDER BY id;";
        if (teacherId.HasValue)
        {
            command.Parameters.AddWithValue("@teacherId", teacherId.Value);
        }

        var examinations = new List<Examination>();
        using (SqliteDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                examinations.Add(MapExamination(reader));
            }
        }

        foreach (Examination examination in examinations)
        {
            LoadQuestionIds(connection, examination);
        }

        return examinations;
    });

    private static Examination? ReadById(SqliteConnection connection, int id)
    {
        Examination? examination;
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = SelectExaminations + " WHERE id = @id;";
            command.Parameters.AddWithValue("@id", id);
            using SqliteDataReader reader = command.ExecuteReader();
            examination = reader.Read() ? MapExamination(reader) : null;
        }

        if (examination is not null)
        {
            LoadQuestionIds(connection, examination);
        }

        return examination;
    }

    private const string SelectExaminations = """
        SELECT id, teacher_id, title, description, duration_minutes,
               available_from_utc, available_until_utc, status
        FROM examinations
        """;

    private static void AddExaminationParameters(SqliteCommand command, Examination examination)
    {
        command.Parameters.AddWithValue("@teacherId", examination.TeacherId);
        command.Parameters.AddWithValue("@title", examination.Title);
        command.Parameters.AddWithValue("@description", examination.Description);
        command.Parameters.AddWithValue("@duration", examination.DurationMinutes);
        command.Parameters.AddWithValue("@availableFrom", FormatDate(examination.AvailableFromUtc));
        command.Parameters.AddWithValue("@availableUntil", FormatDate(examination.AvailableUntilUtc));
        command.Parameters.AddWithValue("@status", examination.Status.ToString());
    }

    private static Examination MapExamination(SqliteDataReader reader)
    {
        string status = reader.GetString(7);
        if (!Enum.TryParse(status, out ExaminationStatus examinationStatus))
        {
            throw new InvalidDataException($"Unknown examination status '{status}' in the database.");
        }

        return new Examination
        {
            Id = reader.GetInt32(0),
            TeacherId = reader.GetInt32(1),
            Title = reader.GetString(2),
            Description = reader.GetString(3),
            DurationMinutes = reader.GetInt32(4),
            AvailableFromUtc = ParseDate(reader, 5),
            AvailableUntilUtc = ParseDate(reader, 6),
            Status = examinationStatus
        };
    }

    private static void LoadQuestionIds(SqliteConnection connection, Examination examination)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT question_id FROM examination_questions
            WHERE examination_id = @id ORDER BY position;
            """;
        command.Parameters.AddWithValue("@id", examination.Id);
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            examination.QuestionIds.Add(reader.GetInt32(0));
        }
    }

    private static string? FormatDate(DateTime? date) =>
        date?.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);

    private static DateTime? ParseDate(SqliteDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal)
            ? null
            : DateTime.Parse(reader.GetString(ordinal), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
}
