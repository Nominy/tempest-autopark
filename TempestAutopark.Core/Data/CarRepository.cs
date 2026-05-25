using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public sealed class CarRepository : RepositoryBase, IEntityRepository<CarRecord>
{
    public CarRepository(MySqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public string Title => "Автомобили";

    public Task<List<CarRecord>> GetAllAsync(string? search = null) =>
        GetFilteredAsync(new CarFilter { Search = search });

    public Task<List<CarRecord>> GetFilteredAsync(CarFilter filter)
    {
        SqlQuery query = CarQueries.BuildListQuery(filter);
        return QueryAsync(query.Sql, query.Parameters, Map);
    }

    public Task<System.Data.DataTable> GetHistoryAsync(int carId)
    {
        const string sql = """
            SELECT 'Продажа' AS Тип, s.sale_date AS Дата,
                   CONCAT(cu.full_name, ', ', s.payment_method, ', ', FORMAT(s.sale_price, 0), ' ₽') AS Описание
            FROM sales s
            JOIN customers cu ON s.customer_id = cu.id
            WHERE s.car_id = @car_id
            UNION ALL
            SELECT 'Сервис' AS Тип, sr.service_date AS Дата,
                   CONCAT(sr.description, ', ', sr.provider, ', ', FORMAT(sr.cost, 0), ' ₽') AS Описание
            FROM service_records sr
            WHERE sr.car_id = @car_id
            ORDER BY 2 DESC
            """;

        return QueryTableAsync(sql, new Dictionary<string, object?> { ["@car_id"] = carId });
    }

    public async Task SaveAsync(CarRecord entity)
    {
        var parameters = ToParameters(entity);
        if (entity.Id == 0)
        {
            entity.Id = await InsertAsync("""
                INSERT INTO cars
                    (vin, model_id, year, color, mileage, engine_volume, horsepower, price, purchase_price, status, supplier_id, dealership_id)
                VALUES
                    (@vin, @model_id, @year, @color, @mileage, @engine_volume, @horsepower, @price, @purchase_price, @status, @supplier_id, @dealership_id)
                """, parameters);
            return;
        }

        await ExecuteAsync("""
            UPDATE cars
            SET vin = @vin, model_id = @model_id, year = @year, color = @color, mileage = @mileage,
                engine_volume = @engine_volume, horsepower = @horsepower, price = @price,
                purchase_price = @purchase_price, status = @status, supplier_id = @supplier_id,
                dealership_id = @dealership_id
            WHERE id = @id
            """, parameters);
    }

    public Task DeleteAsync(CarRecord entity) =>
        ExecuteTransactionAsync(CarQueries.BuildDeleteGraphCommands(entity.Id));

    public CarRecord CreateNew() => new()
    {
        Vin = $"TMPNEW{DateTime.Now:yyyyMMddHHmmss}",
        ModelId = 1,
        Year = DateTime.Today.Year,
        Color = "Белый",
        Mileage = 0,
        EngineVolume = 2.0m,
        Horsepower = 150,
        Price = 1_500_000m,
        PurchasePrice = 1_200_000m,
        Status = "В наличии",
        SupplierId = 1,
        DealershipId = 1
    };

    private static CarRecord Map(MySqlConnector.MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Vin = reader.GetString("vin"),
        Brand = reader.GetString("brand"),
        Model = reader.GetString("model"),
        ModelId = reader.GetInt32("model_id"),
        Year = reader.GetInt32("year"),
        Color = reader.GetString("color"),
        Mileage = reader.GetInt32("mileage"),
        EngineVolume = reader.GetDecimal("engine_volume"),
        Horsepower = reader.GetInt32("horsepower"),
        Price = reader.GetDecimal("price"),
        PurchasePrice = reader.GetDecimal("purchase_price"),
        Status = reader.GetString("status"),
        Supplier = reader.GetString("supplier"),
        SupplierId = reader.GetInt32("supplier_id"),
        Dealership = reader.GetString("dealership"),
        DealershipId = reader.GetInt32("dealership_id")
    };

    private static Dictionary<string, object?> ToParameters(CarRecord entity) => new()
    {
        ["@id"] = entity.Id,
        ["@vin"] = entity.Vin,
        ["@model_id"] = entity.ModelId,
        ["@year"] = entity.Year,
        ["@color"] = entity.Color,
        ["@mileage"] = entity.Mileage,
        ["@engine_volume"] = entity.EngineVolume,
        ["@horsepower"] = entity.Horsepower,
        ["@price"] = entity.Price,
        ["@purchase_price"] = entity.PurchasePrice,
        ["@status"] = entity.Status,
        ["@supplier_id"] = entity.SupplierId,
        ["@dealership_id"] = entity.DealershipId
    };
}
