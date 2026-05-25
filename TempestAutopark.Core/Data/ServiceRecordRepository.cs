using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public sealed class ServiceRecordRepository : RepositoryBase, IEntityRepository<ServiceRecord>
{
    public ServiceRecordRepository(MySqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public string Title => "Сервис";

    public Task<List<ServiceRecord>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT sr.id, sr.car_id, CONCAT(c.vin, ' - ', b.name, ' ', m.name) AS car,
                   sr.service_date, sr.description, sr.cost, sr.provider
            FROM service_records sr
            JOIN cars c ON sr.car_id = c.id
            JOIN models m ON c.model_id = m.id
            JOIN brands b ON m.brand_id = b.id
            WHERE @search = '' OR c.vin LIKE @search OR sr.description LIKE @search OR sr.provider LIKE @search
            ORDER BY sr.id DESC
            """;

        return QueryAsync(sql, SearchParameter(search), reader => new ServiceRecord
        {
            Id = reader.GetInt32("id"),
            CarId = reader.GetInt32("car_id"),
            Car = reader.GetString("car"),
            ServiceDate = reader.GetDateTime("service_date"),
            Description = reader.GetString("description"),
            Cost = reader.GetDecimal("cost"),
            Provider = reader.GetString("provider")
        });
    }

    public async Task SaveAsync(ServiceRecord entity)
    {
        var parameters = ToParameters(entity);
        if (entity.Id == 0)
        {
            entity.Id = await InsertAsync("""
                INSERT INTO service_records (car_id, service_date, description, cost, provider)
                VALUES (@car_id, @service_date, @description, @cost, @provider)
                """, parameters);
            return;
        }

        await ExecuteAsync("""
            UPDATE service_records
            SET car_id = @car_id, service_date = @service_date, description = @description,
                cost = @cost, provider = @provider
            WHERE id = @id
            """, parameters);
    }

    public Task DeleteAsync(ServiceRecord entity) =>
        ExecuteAsync("DELETE FROM service_records WHERE id = @id", new Dictionary<string, object?> { ["@id"] = entity.Id });

    public ServiceRecord CreateNew() => new()
    {
        CarId = 1,
        ServiceDate = DateTime.Today,
        Description = "Плановое обслуживание",
        Cost = 25_000m,
        Provider = "Tempest Service"
    };

    private static Dictionary<string, object?> ToParameters(ServiceRecord entity) => new()
    {
        ["@id"] = entity.Id,
        ["@car_id"] = entity.CarId,
        ["@service_date"] = entity.ServiceDate.Date,
        ["@description"] = entity.Description,
        ["@cost"] = entity.Cost,
        ["@provider"] = entity.Provider
    };
}
