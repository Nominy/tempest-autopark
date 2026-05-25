using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public sealed class DashboardRepository : RepositoryBase
{
    public DashboardRepository(MySqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<DashboardSummary> GetSummaryAsync()
    {
        const string sql = """
            SELECT
                COUNT(*) AS cars_total,
                SUM(CASE WHEN status = 'В наличии' THEN 1 ELSE 0 END) AS cars_available,
                SUM(CASE WHEN status = 'Продан' THEN 1 ELSE 0 END) AS cars_sold,
                COALESCE(SUM(CASE WHEN status = 'В наличии' THEN price ELSE 0 END), 0) AS inventory_value,
                COALESCE((SELECT SUM(sale_price) FROM sales), 0) AS sales_revenue,
                COALESCE((SELECT SUM(salary) FROM employees), 0) AS salary_fund
            FROM cars
            """;

        List<DashboardSummary> rows = await QueryAsync(sql, new Dictionary<string, object?>(), reader => new DashboardSummary
        {
            CarsTotal = reader.GetInt32("cars_total"),
            CarsAvailable = reader.GetInt32("cars_available"),
            CarsSold = reader.GetInt32("cars_sold"),
            InventoryValue = reader.GetDecimal("inventory_value"),
            SalesRevenue = reader.GetDecimal("sales_revenue"),
            SalaryFund = reader.GetDecimal("salary_fund")
        });

        return rows.FirstOrDefault() ?? new DashboardSummary();
    }
}
