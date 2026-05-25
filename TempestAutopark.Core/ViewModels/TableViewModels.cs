using TempestAutopark.Core.Data;
using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.ViewModels;

public sealed class SuppliersViewModel : CrudViewModel<Supplier>
{
    public SuppliersViewModel(SupplierRepository repository) : base(repository)
    {
    }
}

public sealed class DealershipsViewModel : CrudViewModel<Dealership>
{
    public DealershipsViewModel(DealershipRepository repository) : base(repository)
    {
    }
}

public sealed class EmployeesViewModel : CrudViewModel<Employee>
{
    public EmployeesViewModel(EmployeeRepository repository) : base(repository)
    {
    }
}

public sealed class SalesViewModel : CrudViewModel<SaleRecord>
{
    public SalesViewModel(SaleRepository repository) : base(repository)
    {
    }
}

public sealed class ServiceRecordsViewModel : CrudViewModel<ServiceRecord>
{
    public ServiceRecordsViewModel(ServiceRecordRepository repository) : base(repository)
    {
    }
}
