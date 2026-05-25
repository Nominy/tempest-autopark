namespace TempestAutopark.Tests.Database;

public class DockerComposeTests
{
    [Fact]
    public void Compose_file_provides_plug_and_play_mysql_with_seed_mounts()
    {
        string compose = File.ReadAllText(Path.Combine(FindWorkspaceRoot(), "docker-compose.yml"));

        Assert.Contains("mysql:8.4", compose);
        Assert.Contains("3307:3306", compose);
        Assert.Contains("MYSQL_ROOT_PASSWORD: tempest", compose);
        Assert.Contains("./Database/schema.sql:/docker-entrypoint-initdb.d/01-schema.sql:ro", compose);
        Assert.Contains("./Database/seed.sql:/docker-entrypoint-initdb.d/02-seed.sql:ro", compose);
        Assert.Contains("mysqladmin ping", compose);
    }

    [Fact]
    public void App_config_template_targets_docker_mysql()
    {
        string config = File.ReadAllText(Path.Combine(FindWorkspaceRoot(), "TempestAutopark", "config.json"));

        Assert.Contains("\"Port\": 3307", config);
        Assert.Contains("\"Password\": \"tempest\"", config);
        Assert.Contains("\"Database\": \"tempest_autopark\"", config);
    }

    private static string FindWorkspaceRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "TempestAutopark.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate TempestAutopark.sln from test output directory.");
    }
}
