using System.Text.Json;
using MySqlConnector;

namespace TempestAutopark.Core.Configuration;

public sealed class DatabaseConfig
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 3307;
    public string User { get; set; } = "root";
    public string Password { get; set; } = "tempest";
    public string Database { get; set; } = "tempest_autopark";

    public static async Task<DatabaseConfig> LoadOrCreateAsync(string path)
    {
        if (!File.Exists(path))
        {
            var created = new DatabaseConfig();
            await created.SaveAsync(path);
            return created;
        }

        string json = await File.ReadAllTextAsync(path);
        var loaded = JsonSerializer.Deserialize<DatabaseConfig>(json, JsonOptions) ?? new DatabaseConfig();
        loaded.Normalize();
        return loaded;
    }

    public async Task SaveAsync(string path)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(this, JsonOptions);
        await File.WriteAllTextAsync(path, json);
    }

    public string BuildConnectionString(bool includeDatabase = true)
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = Host,
            Port = (uint)Math.Clamp(Port, 1, 65535),
            UserID = User,
            Password = Password,
            CharacterSet = "utf8mb4",
            AllowUserVariables = true,
            TreatTinyAsBoolean = true
        };

        if (includeDatabase)
        {
            builder.Database = Database;
        }

        return builder.ConnectionString;
    }

    private void Normalize()
    {
        Host = string.IsNullOrWhiteSpace(Host) ? "localhost" : Host.Trim();
        User = string.IsNullOrWhiteSpace(User) ? "root" : User.Trim();
        Database = string.IsNullOrWhiteSpace(Database) ? "tempest_autopark" : Database.Trim();
        Port = Math.Clamp(Port, 1, 65535);
        Password ??= "tempest";
    }
}
