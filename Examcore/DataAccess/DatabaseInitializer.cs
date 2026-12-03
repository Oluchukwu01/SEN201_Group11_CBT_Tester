using Examcore.DataAccess.Exceptions;
using Microsoft.Data.Sqlite;

namespace Examcore.DataAccess;

public sealed class DatabaseInitializer
{
    private const int CurrentSchemaVersion = 1;
    private readonly SqliteConnectionFactory _connectionFactory;

    public DatabaseInitializer(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public void Initialize()
    {
        try
        {
            using SqliteConnection connection = _connectionFactory.OpenConnection();
            using SqliteCommand versionCommand = connection.CreateCommand();
            versionCommand.CommandText = "PRAGMA user_version;";
            long schemaVersion = (long)versionCommand.ExecuteScalar()!;
            if (schemaVersion > CurrentSchemaVersion)
            {
                throw new InvalidOperationException(
                    $"Database schema version {schemaVersion} is newer than supported version {CurrentSchemaVersion}.");
            }

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS users (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    username        TEXT NOT NULL COLLATE NOCASE UNIQUE,
                    display_name    TEXT NOT NULL,
                    email           TEXT NOT NULL,
                    password_hash   TEXT NOT NULL,
                    role            TEXT NOT NULL CHECK (role IN ('Teacher', 'Student')),
                    department      TEXT,
                    student_number  TEXT,
                    CHECK ((role = 'Teacher' AND student_number IS NULL) OR
                           (role = 'Student' AND department IS NULL))
                );

                CREATE TABLE IF NOT EXISTS questions (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    text            TEXT NOT NULL,
                    type            TEXT NOT NULL CHECK (type IN ('MultipleChoice', 'TrueFalse', 'ShortAnswer')),
                    options_json    TEXT NOT NULL,
                    correct_answer TEXT NOT NULL,
                    points          REAL NOT NULL CHECK (points > 0)
                );

                CREATE TABLE IF NOT EXISTS examinations (
                    id                  INTEGER PRIMARY KEY AUTOINCREMENT,
                    teacher_id          INTEGER NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
                    title               TEXT NOT NULL,
                    description         TEXT NOT NULL,
                    duration_minutes   INTEGER NOT NULL CHECK (duration_minutes > 0),
                    available_from_utc  TEXT,
                    available_until_utc TEXT,
                    status              TEXT NOT NULL CHECK (status IN ('Draft', 'Published', 'Archived')),
                    CHECK (available_until_utc IS NULL OR available_from_utc IS NULL OR
                           available_until_utc > available_from_utc)
                );

                CREATE TABLE IF NOT EXISTS examination_questions (
                    examination_id INTEGER NOT NULL REFERENCES examinations(id) ON DELETE CASCADE,
                    question_id     INTEGER NOT NULL REFERENCES questions(id) ON DELETE RESTRICT,
                    position        INTEGER NOT NULL CHECK (position >= 0),
                    PRIMARY KEY (examination_id, question_id),
                    UNIQUE (examination_id, position)
                );

                CREATE TABLE IF NOT EXISTS attempts (
                    id                  INTEGER PRIMARY KEY AUTOINCREMENT,
                    examination_id      INTEGER NOT NULL REFERENCES examinations(id) ON DELETE RESTRICT,
                    student_id          INTEGER NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
                    started_at_utc      TEXT NOT NULL,
                    submitted_at_utc    TEXT,
                    status              TEXT NOT NULL CHECK (status IN ('InProgress', 'Submitted', 'AutoSubmitted'))
                );

                CREATE TABLE IF NOT EXISTS attempt_answers (
                    attempt_id  INTEGER NOT NULL REFERENCES attempts(id) ON DELETE CASCADE,
                    question_id INTEGER NOT NULL REFERENCES questions(id) ON DELETE RESTRICT,
                    answer      TEXT NOT NULL,
                    PRIMARY KEY (attempt_id, question_id)
                );

                CREATE TABLE IF NOT EXISTS results (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    attempt_id      INTEGER NOT NULL UNIQUE REFERENCES attempts(id) ON DELETE RESTRICT,
                    student_id      INTEGER NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
                    examination_id  INTEGER NOT NULL REFERENCES examinations(id) ON DELETE RESTRICT,
                    score           REAL NOT NULL CHECK (score >= 0),
                    maximum_score   REAL NOT NULL CHECK (maximum_score >= score),
                    graded_at_utc   TEXT NOT NULL
                );

                CREATE INDEX IF NOT EXISTS ix_examinations_teacher_id ON examinations(teacher_id);
                CREATE INDEX IF NOT EXISTS ix_attempts_student_id ON attempts(student_id);
                CREATE INDEX IF NOT EXISTS ix_attempts_examination_id ON attempts(examination_id);
                CREATE INDEX IF NOT EXISTS ix_results_student_id ON results(student_id);
                PRAGMA user_version = 1;
                """;
            command.ExecuteNonQuery();
        }
        catch (SqliteException exception)
        {
            throw new DataAccessException("Could not initialize the local ExamCore database.", exception);
        }
    }
}
