using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public sealed class SupplierRepository : RepositoryBase, IEntityRepository<Supplier>
{
    public SupplierRepository(MySqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public string Title => "Поставщики";

    public Task<List<Supplier>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT id, name, country, phone, email, rating
            FROM suppliers
            WHERE @search = '' OR name LIKE @search OR country LIKE @search OR phone LIKE @search
            ORDER BY id DESC
            """;

        return QueryAsync(sql, SearchParameter(search), reader => new Supplier
        {
            Id = reader.GetInt32("id"),
            Name = reader.GetString("name"),
            Country = reader.GetString("country"),
            Phone = reader.GetString("phone"),
            Email = reader.GetString("email"),
            Rating = reader.GetDecimal("rating")
        });
    }

    public async Task SaveAsync(Supplier entity)
    {
        var parameters = ToParameters(entity);
        if (entity.Id == 0)
        {
            entity.Id = await InsertAsync("""
                INSERT INTO suppliers (name, country, phone, email, rating)
                VALUES (@name, @country, @phone, @email, @rating)
                """, parameters);
            return;
        }

        await ExecuteAsync("""
            UPDATE suppliers
            SET name = @name, country = @country, phone = @phone, email = @email, rating = @rating
            WHERE id = @id
            """, parameters);
    }

    public Task DeleteAsync(Supplier entity) =>
        ExecuteAsync("DELETE FROM suppliers WHERE id = @id", new Dictionary<string, object?> { ["@id"] = entity.Id });

    public Supplier CreateNew() => new()
    {
        Name = "Новый поставщик",
        Country = "Россия",
        Phone = "+7 900 000-00-00",
        Email = "supplier@example.com",
        Rating = 4.5m
    };

    private static Dictionary<string, object?> ToParameters(Supplier entity) => new()
    {
        ["@id"] = entity.Id,
        ["@name"] = entity.Name,
        ["@country"] = entity.Country,
        ["@phone"] = entity.Phone,
        ["@email"] = entity.Email,
        ["@rating"] = entity.Rating
    };
}
