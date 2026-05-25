using TempestAutopark.Core.Data;
using TempestAutopark.Core.Models;

namespace TempestAutopark.Tests.Data;

public class CarQueryBuilderTests
{
    [Fact]
    public void BuildListQuery_uses_parameters_for_all_user_supplied_filters()
    {
        var filter = new CarFilter
        {
            Search = "A4 VIN0001",
            BrandId = 2,
            SupplierId = 4,
            DealershipId = 3,
            Status = "В наличии",
            MinPrice = 1_000_000m,
            MaxPrice = 2_500_000m,
            MinYear = 2018,
            MaxYear = 2024
        };

        SqlQuery query = CarQueries.BuildListQuery(filter);

        Assert.DoesNotContain("A4 VIN0001", query.Sql);
        Assert.DoesNotContain("В наличии", query.Sql);
        Assert.Contains("c.vin LIKE @search", query.Sql);
        Assert.Contains("m.name LIKE @search", query.Sql);
        Assert.Contains("b.name LIKE @search", query.Sql);
        Assert.Contains("m.brand_id = @brand_id", query.Sql);
        Assert.Contains("c.supplier_id = @supplier_id", query.Sql);
        Assert.Contains("c.dealership_id = @dealership_id", query.Sql);
        Assert.Contains("c.status = @status", query.Sql);
        Assert.Contains("c.price >= @min_price", query.Sql);
        Assert.Contains("c.price <= @max_price", query.Sql);
        Assert.Contains("c.year >= @min_year", query.Sql);
        Assert.Contains("c.year <= @max_year", query.Sql);
        Assert.Equal("%A4 VIN0001%", query.Parameters["@search"]);
        Assert.Equal(2, query.Parameters["@brand_id"]);
        Assert.Equal(4, query.Parameters["@supplier_id"]);
        Assert.Equal(3, query.Parameters["@dealership_id"]);
        Assert.Equal("В наличии", query.Parameters["@status"]);
        Assert.Equal(1_000_000m, query.Parameters["@min_price"]);
        Assert.Equal(2_500_000m, query.Parameters["@max_price"]);
        Assert.Equal(2018, query.Parameters["@min_year"]);
        Assert.Equal(2024, query.Parameters["@max_year"]);
    }

    [Fact]
    public void BuildListQuery_omits_optional_where_clause_when_filter_is_empty()
    {
        SqlQuery query = CarQueries.BuildListQuery(new CarFilter());

        Assert.DoesNotContain(" WHERE ", query.Sql);
        Assert.Empty(query.Parameters);
        Assert.Contains("ORDER BY c.id DESC", query.Sql);
    }

    [Fact]
    public void BuildDeleteGraphCommands_deletes_child_rows_before_parent_car()
    {
        IReadOnlyList<SqlQuery> commands = CarQueries.BuildDeleteGraphCommands(carId: 42);

        Assert.Equal(3, commands.Count);
        Assert.Equal("DELETE FROM service_records WHERE car_id = @id", commands[0].Sql);
        Assert.Equal("DELETE FROM sales WHERE car_id = @id", commands[1].Sql);
        Assert.Equal("DELETE FROM cars WHERE id = @id", commands[2].Sql);
        Assert.All(commands, command => Assert.Equal(42, command.Parameters["@id"]));
    }
}
