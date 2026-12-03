using Examcore.DataAccess.Exceptions;
using Microsoft.Data.Sqlite;

namespace Examcore.DataAccess.Repositories;

public abstract class RepositoryBase
{
    private readonly SqliteConnectionFactory _connectionFactory;

    protected RepositoryBase(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    protected T Execute<T>(Func<SqliteConnection, T> operation)
    {
        try
        {
            using SqliteConnection connection = _connectionFactory.OpenConnection();
            return operation(connection);
        }
        catch (SqliteException exception)
        {
            throw new DataAccessException("A database operation failed. Check the supplied data and try again.", exception);
        }
    }

    protected void Execute(Action<SqliteConnection> operation)
    {
        Execute(connection =>
        {
            operation(connection);
            return true;
        });
    }
}
