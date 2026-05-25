using System.Data;
using MySqlConnector;

namespace TempestAutopark.Core.Data;

public abstract class RepositoryBase
{
    private readonly MySqlConnectionFactory _connectionFactory;

    protected RepositoryBase(MySqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    protected async Task<List<T>> QueryAsync<T>(
        string sql,
        IReadOnlyDictionary<string, object?> parameters,
        Func<MySqlDataReader, T> map)
    {
        var result = new List<T>();
        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlCommand command = CreateCommand(connection, sql, parameters);
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(map(reader));
        }

        return result;
    }

    protected async Task<int> ExecuteAsync(string sql, IReadOnlyDictionary<string, object?> parameters)
    {
        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlCommand command = CreateCommand(connection, sql, parameters);
        return await command.ExecuteNonQueryAsync();
    }

    protected async Task ExecuteTransactionAsync(IEnumerable<SqlQuery> queries)
    {
        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            foreach (SqlQuery query in queries)
            {
                await using MySqlCommand command = CreateCommand(connection, query.Sql, query.Parameters);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    protected async Task<int> InsertAsync(string sql, IReadOnlyDictionary<string, object?> parameters)
    {
        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlCommand command = CreateCommand(connection, sql, parameters);
        await command.ExecuteNonQueryAsync();
        return (int)command.LastInsertedId;
    }

    protected async Task<DataTable> QueryTableAsync(string sql, IReadOnlyDictionary<string, object?> parameters)
    {
        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlCommand command = CreateCommand(connection, sql, parameters);
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    protected static IReadOnlyDictionary<string, object?> SearchParameter(string? search)
    {
        return new Dictionary<string, object?>
        {
            ["@search"] = string.IsNullOrWhiteSpace(search) ? "" : $"%{search.Trim()}%"
        };
    }

    private static MySqlCommand CreateCommand(
        MySqlConnection connection,
        string sql,
        IReadOnlyDictionary<string, object?> parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach ((string key, object? value) in parameters)
        {
            command.Parameters.AddWithValue(key, value ?? DBNull.Value);
        }

        return command;
    }
}
