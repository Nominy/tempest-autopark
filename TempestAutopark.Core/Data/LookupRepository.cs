using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public sealed class LookupRepository : RepositoryBase
{
    public LookupRepository(MySqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public Task<List<LookupItem>> GetBrandsAsync() =>
        LookupAsync("SELECT id, name FROM brands ORDER BY name");

    public Task<List<LookupItem>> GetModelsAsync() =>
        LookupAsync("""
            SELECT m.id, CONCAT(b.name, ' ', m.name) AS name
            FROM models m
            JOIN brands b ON m.brand_id = b.id
            ORDER BY b.name, m.name
            """);

    public Task<List<LookupItem>> GetSuppliersAsync() =>
        LookupAsync("SELECT id, name FROM suppliers ORDER BY name");

    public Task<List<LookupItem>> GetDealershipsAsync() =>
        LookupAsync("SELECT id, CONCAT(city, ' - ', name) AS name FROM dealerships ORDER BY city, name");

    public Task<List<LookupItem>> GetCustomersAsync() =>
        LookupAsync("SELECT id, full_name AS name FROM customers ORDER BY full_name");

    public Task<List<LookupItem>> GetEmployeesAsync() =>
        LookupAsync("SELECT id, full_name AS name FROM employees ORDER BY full_name");

    public Task<List<LookupItem>> GetCarsAsync() =>
        LookupAsync("""
            SELECT c.id, CONCAT(c.vin, ' - ', b.name, ' ', m.name) AS name
            FROM cars c
            JOIN models m ON c.model_id = m.id
            JOIN brands b ON m.brand_id = b.id
            ORDER BY c.id DESC
            """);

    private Task<List<LookupItem>> LookupAsync(string sql)
    {
        return QueryAsync(sql, new Dictionary<string, object?>(), reader => new LookupItem
        {
            Id = reader.GetInt32("id"),
            Name = reader.GetString("name")
        });
    }
}
