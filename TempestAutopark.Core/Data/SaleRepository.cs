using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public sealed class SaleRepository : RepositoryBase, IEntityRepository<SaleRecord>
{
    public SaleRepository(MySqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public string Title => "Продажи";

    public Task<List<SaleRecord>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT s.id, s.car_id, CONCAT(c.vin, ' - ', b.name, ' ', m.name) AS car,
                   s.customer_id, cu.full_name AS customer,
                   s.employee_id, e.full_name AS employee,
                   s.sale_date, s.sale_price, s.payment_method
            FROM sales s
            JOIN cars c ON s.car_id = c.id
            JOIN models m ON c.model_id = m.id
            JOIN brands b ON m.brand_id = b.id
            JOIN customers cu ON s.customer_id = cu.id
            JOIN employees e ON s.employee_id = e.id
            WHERE @search = '' OR c.vin LIKE @search OR cu.full_name LIKE @search OR e.full_name LIKE @search
            ORDER BY s.id DESC
            """;

        return QueryAsync(sql, SearchParameter(search), reader => new SaleRecord
        {
            Id = reader.GetInt32("id"),
            CarId = reader.GetInt32("car_id"),
            Car = reader.GetString("car"),
            CustomerId = reader.GetInt32("customer_id"),
            Customer = reader.GetString("customer"),
            EmployeeId = reader.GetInt32("employee_id"),
            Employee = reader.GetString("employee"),
            SaleDate = reader.GetDateTime("sale_date"),
            SalePrice = reader.GetDecimal("sale_price"),
            PaymentMethod = reader.GetString("payment_method")
        });
    }

    public async Task SaveAsync(SaleRecord entity)
    {
        var parameters = ToParameters(entity);
        if (entity.Id == 0)
        {
            entity.Id = await InsertAsync("""
                INSERT INTO sales (car_id, customer_id, employee_id, sale_date, sale_price, payment_method)
                VALUES (@car_id, @customer_id, @employee_id, @sale_date, @sale_price, @payment_method)
                """, parameters);
        }
        else
        {
            await ExecuteAsync("""
                UPDATE sales
                SET car_id = @car_id, customer_id = @customer_id, employee_id = @employee_id,
                    sale_date = @sale_date, sale_price = @sale_price, payment_method = @payment_method
                WHERE id = @id
                """, parameters);
        }

        await ExecuteAsync("UPDATE cars SET status = 'Продан' WHERE id = @car_id", parameters);
    }

    public async Task DeleteAsync(SaleRecord entity)
    {
        await ExecuteAsync("DELETE FROM sales WHERE id = @id", new Dictionary<string, object?> { ["@id"] = entity.Id });
        await ExecuteAsync("UPDATE cars SET status = 'В наличии' WHERE id = @car_id", new Dictionary<string, object?> { ["@car_id"] = entity.CarId });
    }

    public SaleRecord CreateNew() => new()
    {
        CarId = 1,
        CustomerId = 1,
        EmployeeId = 1,
        SaleDate = DateTime.Today,
        SalePrice = 1_500_000m,
        PaymentMethod = "Наличные"
    };

    private static Dictionary<string, object?> ToParameters(SaleRecord entity) => new()
    {
        ["@id"] = entity.Id,
        ["@car_id"] = entity.CarId,
        ["@customer_id"] = entity.CustomerId,
        ["@employee_id"] = entity.EmployeeId,
        ["@sale_date"] = entity.SaleDate.Date,
        ["@sale_price"] = entity.SalePrice,
        ["@payment_method"] = entity.PaymentMethod
    };
}
