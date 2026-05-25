namespace TempestAutopark.Core.Models;

public sealed class CarFilter
{
    public string? Search { get; set; }
    public int? BrandId { get; set; }
    public int? SupplierId { get; set; }
    public int? DealershipId { get; set; }
    public string? Status { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinYear { get; set; }
    public int? MaxYear { get; set; }
}
