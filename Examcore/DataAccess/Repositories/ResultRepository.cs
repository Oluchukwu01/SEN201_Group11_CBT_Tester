using System.Globalization;
using Examcore.BusinessLogic.Interfaces.Repositories;
using Examcore.BusinessLogic.Models;
using Microsoft.Data.Sqlite;

namespace Examcore.DataAccess.Repositories;

public sealed class ResultRepository : RepositoryBase, IResultRepository
{
    public ResultRepository(SqliteConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public int Save(Result result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO results (attempt_id, student_id, examination_id, score, maximum_score, graded_at_utc)
                VALUES (@attemptId, @studentId, @examinationId, @score, @maximumScore, @gradedAt);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("@attemptId", result.AttemptId);
            command.Parameters.AddWithValue("@studentId", result.StudentId);
            command.Parameters.AddWithValue("@examinationId", result.ExaminationId);
            command.Parameters.AddWithValue("@score", Convert.ToDouble(result.Score));
            command.Parameters.AddWithValue("@maximumScore", Convert.ToDouble(result.MaximumScore));
            command.Parameters.AddWithValue("@gradedAt", result.GradedAtUtc.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture));
            return Convert.ToInt32(command.ExecuteScalar());
        });
    }

    public Result? GetByAttemptId(int attemptId) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = SelectResults + " WHERE attempt_id = @value;";
        command.Parameters.AddWithValue("@value", attemptId);
        using SqliteDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapResult(reader) : null;
    });

    public IReadOnlyList<Result> GetByStudentId(int studentId) => GetMany("WHERE student_id = @value", studentId);

    public IReadOnlyList<Result> GetAll() => GetMany("", null);

    private IReadOnlyList<Result> GetMany(string filter, int? id) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = SelectResults + $" {filter} ORDER BY graded_at_utc DESC;";
        if (id.HasValue)
        {
            command.Parameters.AddWithValue("@value", id.Value);
        }

        using SqliteDataReader reader = command.ExecuteReader();
        var results = new List<Result>();
        while (reader.Read())
        {
            results.Add(MapResult(reader));
        }

        return results;
    });

    private const string SelectResults = """
        SELECT id, attempt_id, student_id, examination_id, score, maximum_score, graded_at_utc
        FROM results
        """;

    private static Result MapResult(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        AttemptId = reader.GetInt32(1),
        StudentId = reader.GetInt32(2),
        ExaminationId = reader.GetInt32(3),
        Score = Convert.ToDecimal(reader.GetDouble(4)),
        MaximumScore = Convert.ToDecimal(reader.GetDouble(5)),
        GradedAtUtc = DateTime.Parse(reader.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
    };
}
