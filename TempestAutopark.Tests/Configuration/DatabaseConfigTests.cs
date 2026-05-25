using TempestAutopark.Core.Configuration;

namespace TempestAutopark.Tests.Configuration;

public class DatabaseConfigTests
{
    [Fact]
    public async Task LoadOrCreateAsync_creates_default_config_when_file_is_missing()
    {
        string directory = Path.Combine(Path.GetTempPath(), "tempest-autopark-tests", Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, "config.json");

        DatabaseConfig config = await DatabaseConfig.LoadOrCreateAsync(path);

        Assert.True(File.Exists(path));
        Assert.Equal("localhost", config.Host);
        Assert.Equal(3307, config.Port);
        Assert.Equal("root", config.User);
        Assert.Equal("tempest", config.Password);
        Assert.Equal("tempest_autopark", config.Database);
    }

    [Fact]
    public async Task SaveAsync_persists_connection_settings_for_next_load()
    {
        string directory = Path.Combine(Path.GetTempPath(), "tempest-autopark-tests", Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, "config.json");
        var config = new DatabaseConfig
        {
            Host = "127.0.0.1",
            Port = 3307,
            User = "coursework",
            Password = "secret",
            Database = "tempest_autopark_demo"
        };

        await config.SaveAsync(path);
        DatabaseConfig reloaded = await DatabaseConfig.LoadOrCreateAsync(path);

        Assert.Equal("127.0.0.1", reloaded.Host);
        Assert.Equal(3307, reloaded.Port);
        Assert.Equal("coursework", reloaded.User);
        Assert.Equal("secret", reloaded.Password);
        Assert.Equal("tempest_autopark_demo", reloaded.Database);
    }

    [Fact]
    public void BuildConnectionString_can_include_or_skip_database_name()
    {
        var config = new DatabaseConfig
        {
            Host = "db.local",
            Port = 3310,
            User = "root",
            Password = "pass",
            Database = "tempest_autopark"
        };

        string withDatabase = config.BuildConnectionString(includeDatabase: true);
        string withoutDatabase = config.BuildConnectionString(includeDatabase: false);

        Assert.Contains("Server=db.local", withDatabase);
        Assert.Contains("Port=3310", withDatabase);
        Assert.Contains("User ID=root", withDatabase);
        Assert.Contains("Password=pass", withDatabase);
        Assert.Contains("Database=tempest_autopark", withDatabase);
        Assert.DoesNotContain("Database=", withoutDatabase);
    }
}
