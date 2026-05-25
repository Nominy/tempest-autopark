using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public sealed class EmployeeRepository : RepositoryBase, IEntityRepository<Employee>
{
    public EmployeeRepository(MySqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public string Title => "Сотрудники";

    public Task<List<Employee>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT e.id, e.dealership_id, d.name AS dealership, e.full_name, e.position, e.salary, e.hire_date
            FROM employees e
            JOIN dealerships d ON e.dealership_id = d.id
            WHERE @search = '' OR e.full_name LIKE @search OR e.position LIKE @search OR d.name LIKE @search
            ORDER BY e.id DESC
            """;

        return QueryAsync(sql, SearchParameter(search), reader => new Employee
        {
            Id = reader.GetInt32("id"),
            DealershipId = reader.GetInt32("dealership_id"),
            Dealership = reader.GetString("dealership"),
            FullName = reader.GetString("full_name"),
            Position = reader.GetString("position"),
            Salary = reader.GetDecimal("salary"),
            HireDate = reader.GetDateTime("hire_date")
        });
    }

    public async Task SaveAsync(Employee entity)
    {
        var parameters = ToParameters(entity);
        if (entity.Id == 0)
        {
            entity.Id = await InsertAsync("""
                INSERT INTO employees (dealership_id, full_name, position, salary, hire_date)
                VALUES (@dealership_id, @full_name, @position, @salary, @hire_date)
                """, parameters);
            return;
        }

        await ExecuteAsync("""
            UPDATE employees
            SET dealership_id = @dealership_id, full_name = @full_name, position = @position,
                salary = @salary, hire_date = @hire_date
            WHERE id = @id
            """, parameters);
    }

    public Task DeleteAsync(Employee entity) =>
        ExecuteAsync("DELETE FROM employees WHERE id = @id", new Dictionary<string, object?> { ["@id"] = entity.Id });

    public Employee CreateNew() => new()
    {
        DealershipId = 1,
        FullName = "Новый сотрудник",
        Position = "Менеджер",
        Salary = 75_000m,
        HireDate = DateTime.Today
    };

    private static Dictionary<string, object?> ToParameters(Employee entity) => new()
    {
        ["@id"] = entity.Id,
        ["@dealership_id"] = entity.DealershipId,
        ["@full_name"] = entity.FullName,
        ["@position"] = entity.Position,
        ["@salary"] = entity.Salary,
        ["@hire_date"] = entity.HireDate.Date
    };
}
