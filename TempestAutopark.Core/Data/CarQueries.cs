using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public static class CarQueries
{
    public static SqlQuery BuildListQuery(CarFilter filter)
    {
        var parameters = new Dictionary<string, object?>();
        var where = new List<string>();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            where.Add("(c.vin LIKE @search OR m.name LIKE @search OR b.name LIKE @search OR c.color LIKE @search)");
            parameters["@search"] = $"%{filter.Search.Trim()}%";
        }

        if (filter.BrandId is not null)
        {
            where.Add("m.brand_id = @brand_id");
            parameters["@brand_id"] = filter.BrandId.Value;
        }

        if (filter.SupplierId is not null)
        {
            where.Add("c.supplier_id = @supplier_id");
            parameters["@supplier_id"] = filter.SupplierId.Value;
        }

        if (filter.DealershipId is not null)
        {
            where.Add("c.dealership_id = @dealership_id");
            parameters["@dealership_id"] = filter.DealershipId.Value;
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            where.Add("c.status = @status");
            parameters["@status"] = filter.Status.Trim();
        }

        if (filter.MinPrice is not null)
        {
            where.Add("c.price >= @min_price");
            parameters["@min_price"] = filter.MinPrice.Value;
        }

        if (filter.MaxPrice is not null)
        {
            where.Add("c.price <= @max_price");
            parameters["@max_price"] = filter.MaxPrice.Value;
        }

        if (filter.MinYear is not null)
        {
            where.Add("c.year >= @min_year");
            parameters["@min_year"] = filter.MinYear.Value;
        }

        if (filter.MaxYear is not null)
        {
            where.Add("c.year <= @max_year");
            parameters["@max_year"] = filter.MaxYear.Value;
        }

        string sql = """
            SELECT
                c.id,
                c.vin,
                b.name AS brand,
                m.name AS model,
                c.model_id,
                c.year,
                c.color,
                c.mileage,
                c.engine_volume,
                c.horsepower,
                c.price,
                c.purchase_price,
                c.status,
                s.name AS supplier,
                c.supplier_id,
                d.name AS dealership,
                c.dealership_id
            FROM cars c
            JOIN models m ON c.model_id = m.id
            JOIN brands b ON m.brand_id = b.id
            JOIN suppliers s ON c.supplier_id = s.id
            JOIN dealerships d ON c.dealership_id = d.id
            """;

        if (where.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", where);
        }

        sql += " ORDER BY c.id DESC";
        return new SqlQuery(sql, parameters);
    }

    public static IReadOnlyList<SqlQuery> BuildDeleteGraphCommands(int carId)
    {
        var parameters = new Dictionary<string, object?> { ["@id"] = carId };
        return
        [
            new SqlQuery("DELETE FROM service_records WHERE car_id = @id", parameters),
            new SqlQuery("DELETE FROM sales WHERE car_id = @id", parameters),
            new SqlQuery("DELETE FROM cars WHERE id = @id", parameters)
        ];
    }
}
