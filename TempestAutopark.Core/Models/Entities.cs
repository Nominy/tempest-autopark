using System.Data;

namespace TempestAutopark.Core.Models;

public sealed class Supplier : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public decimal Rating { get; set; } = 4.5m;
}

public sealed class Dealership : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
    public string Address { get; set; } = "";
    public string Manager { get; set; } = "";
}

public sealed class Employee : IEntity
{
    public int Id { get; set; }
    public int DealershipId { get; set; } = 1;
    public string Dealership { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Position { get; set; } = "";
    public decimal Salary { get; set; } = 75_000m;
    public DateTime HireDate { get; set; } = DateTime.Today;
}

public sealed class Brand : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
}

public sealed class CarRecord : IEntity
{
    public int Id { get; set; }
    public string Vin { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public int ModelId { get; set; } = 1;
    public int Year { get; set; } = DateTime.Today.Year;
    public string Color { get; set; } = "";
    public int Mileage { get; set; }
    public decimal EngineVolume { get; set; } = 2.0m;
    public int Horsepower { get; set; } = 150;
    public decimal Price { get; set; } = 1_500_000m;
    public decimal PurchasePrice { get; set; } = 1_200_000m;
    public string Status { get; set; } = "В наличии";
    public string Supplier { get; set; } = "";
    public int SupplierId { get; set; } = 1;
    public string Dealership { get; set; } = "";
    public int DealershipId { get; set; } = 1;
}

public sealed class Customer : IEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string City { get; set; } = "";
}

public sealed class SaleRecord : IEntity
{
    public int Id { get; set; }
    public int CarId { get; set; } = 1;
    public string Car { get; set; } = "";
    public int CustomerId { get; set; } = 1;
    public string Customer { get; set; } = "";
    public int EmployeeId { get; set; } = 1;
    public string Employee { get; set; } = "";
    public DateTime SaleDate { get; set; } = DateTime.Today;
    public decimal SalePrice { get; set; } = 1_500_000m;
    public string PaymentMethod { get; set; } = "Наличные";
}

public sealed class ServiceRecord : IEntity
{
    public int Id { get; set; }
    public int CarId { get; set; } = 1;
    public string Car { get; set; } = "";
    public DateTime ServiceDate { get; set; } = DateTime.Today;
    public string Description { get; set; } = "";
    public decimal Cost { get; set; } = 25_000m;
    public string Provider { get; set; } = "";
}

public sealed class Expense : IEntity
{
    public int Id { get; set; }
    public int DealershipId { get; set; } = 1;
    public string Dealership { get; set; } = "";
    public DateTime ExpenseDate { get; set; } = DateTime.Today;
    public string Category { get; set; } = "";
    public decimal Amount { get; set; }
    public string Comment { get; set; } = "";
}

public sealed class DashboardSummary
{
    public int CarsTotal { get; set; }
    public int CarsAvailable { get; set; }
    public int CarsSold { get; set; }
    public decimal InventoryValue { get; set; }
    public decimal SalesRevenue { get; set; }
    public decimal SalaryFund { get; set; }
}

public sealed class ReportTable
{
    public string Title { get; set; } = "";
    public DataTable Data { get; set; } = new();

    public override string ToString() => Title;
}
