namespace TempestAutopark.Tests.Database;

public class DatabaseScriptTests
{
    [Fact]
    public void Schema_defines_core_autopark_tables_and_relationships()
    {
        string schema = File.ReadAllText(Path.Combine(FindWorkspaceRoot(), "Database", "schema.sql"));

        Assert.Contains("SET NAMES utf8mb4", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `suppliers`", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `dealerships`", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `employees`", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `brands`", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `models`", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `cars`", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `customers`", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `sales`", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `service_records`", schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS `expenses`", schema);
        Assert.Contains("FOREIGN KEY (`supplier_id`) REFERENCES `suppliers` (`id`)", schema);
        Assert.Contains("FOREIGN KEY (`dealership_id`) REFERENCES `dealerships` (`id`)", schema);
        Assert.Contains("FOREIGN KEY (`car_id`) REFERENCES `cars` (`id`)", schema);
    }

    [Fact]
    public void Seed_script_generates_coursework_sized_deterministic_dataset()
    {
        string seed = File.ReadAllText(Path.Combine(FindWorkspaceRoot(), "Database", "seed.sql"));

        Assert.Contains("SET NAMES utf8mb4", seed);
        Assert.Contains("WHILE supplier_index <= 20 DO", seed);
        Assert.Contains("WHILE employee_index <= 50 DO", seed);
        Assert.Contains("WHILE customer_index <= 150 DO", seed);
        Assert.Contains("WHILE car_index <= 1000 DO", seed);
        Assert.Contains("WHILE sale_index <= 260 DO", seed);
        Assert.Contains("WHILE service_index <= 320 DO", seed);
        Assert.Contains("CALL seed_tempest_autopark()", seed);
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
