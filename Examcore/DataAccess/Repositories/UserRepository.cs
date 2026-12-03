using Examcore.BusinessLogic.Interfaces.Repositories;
using Examcore.BusinessLogic.Models;
using Microsoft.Data.Sqlite;

namespace Examcore.DataAccess.Repositories;

public sealed class UserRepository : RepositoryBase, IUserRepository
{
    public UserRepository(SqliteConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public int Create(User user, string passwordHash)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        return Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO users (username, display_name, email, password_hash, role, department, student_number)
                VALUES (@username, @displayName, @email, @passwordHash, @role, @department, @studentNumber);
                SELECT last_insert_rowid();
                """;
            AddUserParameters(command, user);
            command.Parameters.AddWithValue("@passwordHash", passwordHash);
            return Convert.ToInt32(command.ExecuteScalar());
        });
    }

    public User? GetById(int id) => GetSingle("WHERE id = @value", id);

    public User? GetByUsername(string username)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        return Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = SelectUsers + " WHERE username = @value COLLATE NOCASE;";
            command.Parameters.AddWithValue("@value", username);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? MapUser(reader) : null;
        });
    }

    public string? GetPasswordHash(string username)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        return Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT password_hash FROM users WHERE username = @username COLLATE NOCASE;";
            command.Parameters.AddWithValue("@username", username);
            return command.ExecuteScalar() as string;
        });
    }

    public IReadOnlyList<User> GetAll() => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = SelectUsers + " ORDER BY display_name COLLATE NOCASE;";
        using SqliteDataReader reader = command.ExecuteReader();
        var users = new List<User>();
        while (reader.Read())
        {
            users.Add(MapUser(reader));
        }

        return users;
    });

    public void Update(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        Execute(connection =>
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                UPDATE users
                SET username = @username, display_name = @displayName, email = @email,
                    role = @role, department = @department, student_number = @studentNumber
                WHERE id = @id;
                """;
            AddUserParameters(command, user);
            command.Parameters.AddWithValue("@id", user.Id);
            if (command.ExecuteNonQuery() == 0)
            {
                throw new KeyNotFoundException($"User {user.Id} does not exist.");
            }
        });
    }

    public void Delete(int id) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM users WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id);
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"User {id} does not exist.");
        }
    });

    private User? GetSingle(string whereClause, int id) => Execute(connection =>
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = SelectUsers + $" {whereClause};";
        command.Parameters.AddWithValue("@value", id);
        using SqliteDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    });

    private const string SelectUsers = """
        SELECT id, username, display_name, email, role, department, student_number
        FROM users
        """;

    private static void AddUserParameters(SqliteCommand command, User user)
    {
        command.Parameters.AddWithValue("@username", user.Username);
        command.Parameters.AddWithValue("@displayName", user.DisplayName);
        command.Parameters.AddWithValue("@email", user.Email);
        command.Parameters.AddWithValue("@role", user.Role.ToString());
        command.Parameters.AddWithValue("@department", user is Teacher teacher ? teacher.Department : DBNull.Value);
        command.Parameters.AddWithValue("@studentNumber", user is Student student ? student.StudentNumber : DBNull.Value);
    }

    private static User MapUser(SqliteDataReader reader)
    {
        string role = reader.GetString(4);
        User user = role switch
        {
            nameof(UserRole.Teacher) => new Teacher { Department = reader.IsDBNull(5) ? string.Empty : reader.GetString(5) },
            nameof(UserRole.Student) => new Student { StudentNumber = reader.IsDBNull(6) ? string.Empty : reader.GetString(6) },
            _ => throw new InvalidDataException($"Unknown user role '{role}' in the database.")
        };

        user.Id = reader.GetInt32(0);
        user.Username = reader.GetString(1);
        user.DisplayName = reader.GetString(2);
        user.Email = reader.GetString(3);
        return user;
    }
}