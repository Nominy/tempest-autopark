using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public sealed class DealershipRepository : RepositoryBase, IEntityRepository<Dealership>
{
    public DealershipRepository(MySqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public string Title => "Автосалоны";

    public Task<List<Dealership>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT id, name, city, address, manager
            FROM dealerships
            WHERE @search = '' OR name LIKE @search OR city LIKE @search OR manager LIKE @search
            ORDER BY id DESC
            """;

        return QueryAsync(sql, SearchParameter(search), reader => new Dealership
        {
            Id = reader.GetInt32("id"),
            Name = reader.GetString("name"),
            City = reader.GetString("city"),
            Address = reader.GetString("address"),
            Manager = reader.GetString("manager")
        });
    }

    public async Task SaveAsync(Dealership entity)
    {
        var parameters = ToParameters(entity);
        if (entity.Id == 0)
        {
            entity.Id = await InsertAsync("""
                INSERT INTO dealerships (name, city, address, manager)
                VALUES (@name, @city, @address, @manager)
                """, parameters);
            return;
        }

        await ExecuteAsync("""
            UPDATE dealerships
            SET name = @name, city = @city, address = @address, manager = @manager
            WHERE id = @id
            """, parameters);
    }

    public Task DeleteAsync(Dealership entity) =>
        ExecuteAsync("DELETE FROM dealerships WHERE id = @id", new Dictionary<string, object?> { ["@id"] = entity.Id });

    public Dealership CreateNew() => new()
    {
        Name = "Новый автосалон",
        City = "Москва",
        Address = "Новый адрес",
        Manager = "Новый менеджер"
    };

    private static Dictionary<string, object?> ToParameters(Dealership entity) => new()
    {
        ["@id"] = entity.Id,
        ["@name"] = entity.Name,
        ["@city"] = entity.City,
        ["@address"] = entity.Address,
        ["@manager"] = entity.Manager
    };
}
