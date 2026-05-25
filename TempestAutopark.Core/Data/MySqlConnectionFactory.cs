using MySqlConnector;
using TempestAutopark.Core.Configuration;

namespace TempestAutopark.Core.Data;

public sealed class MySqlConnectionFactory
{
    private readonly DatabaseConfig _config;

    public MySqlConnectionFactory(DatabaseConfig config)
    {
        _config = config;
    }

    public MySqlConnection CreateConnection(bool includeDatabase = true)
    {
        return new MySqlConnection(_config.BuildConnectionString(includeDatabase));
    }

    public async Task TestConnectionAsync(bool includeDatabase = true)
    {
        await using MySqlConnection connection = CreateConnection(includeDatabase);
        await connection.OpenAsync();
    }
}
