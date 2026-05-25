using System.Collections.ObjectModel;
using System.Data;
using System.Windows.Input;
using TempestAutopark.Core.Data;
using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.ViewModels;

public sealed class CarsViewModel : CrudViewModel<CarRecord>
{
    private readonly CarRepository _repository;
    private readonly LookupRepository _lookups;
    private LookupItem? _selectedBrand;
    private LookupItem? _selectedSupplier;
    private LookupItem? _selectedDealership;
    private string? _selectedStatus;
    private decimal? _minPrice;
    private decimal? _maxPrice;
    private int? _minYear;
    private int? _maxYear;
    private DataTable _selectedHistory = new();

    public CarsViewModel(CarRepository repository, LookupRepository lookups) : base(repository)
    {
        _repository = repository;
        _lookups = lookups;
        ApplyFiltersCommand = new AsyncRelayCommand(LoadAsync);
        ClearFiltersCommand = new RelayCommand(ClearFilters);
    }

    public ObservableCollection<LookupItem> Brands { get; } = [];
    public ObservableCollection<LookupItem> Suppliers { get; } = [];
    public ObservableCollection<LookupItem> Dealerships { get; } = [];
    public IReadOnlyList<string> Statuses { get; } = ["", "В наличии", "Продан", "Резерв"];

    public LookupItem? SelectedBrand
    {
        get => _selectedBrand;
        set => SetProperty(ref _selectedBrand, value);
    }

    public LookupItem? SelectedSupplier
    {
        get => _selectedSupplier;
        set => SetProperty(ref _selectedSupplier, value);
    }

    public LookupItem? SelectedDealership
    {
        get => _selectedDealership;
        set => SetProperty(ref _selectedDealership, value);
    }

    public string? SelectedStatus
    {
        get => _selectedStatus;
        set => SetProperty(ref _selectedStatus, value);
    }

    public decimal? MinPrice
    {
        get => _minPrice;
        set => SetProperty(ref _minPrice, value);
    }

    public decimal? MaxPrice
    {
        get => _maxPrice;
        set => SetProperty(ref _maxPrice, value);
    }

    public int? MinYear
    {
        get => _minYear;
        set => SetProperty(ref _minYear, value);
    }

    public int? MaxYear
    {
        get => _maxYear;
        set => SetProperty(ref _maxYear, value);
    }

    public ICommand ApplyFiltersCommand { get; }
    public ICommand ClearFiltersCommand { get; }

    public DataTable SelectedHistory
    {
        get => _selectedHistory;
        private set => SetProperty(ref _selectedHistory, value);
    }

    public async Task LoadLookupsAsync()
    {
        try
        {
            await FillAsync(Brands, await _lookups.GetBrandsAsync());
            await FillAsync(Suppliers, await _lookups.GetSuppliersAsync());
            await FillAsync(Dealerships, await _lookups.GetDealershipsAsync());
        }
        catch (Exception ex)
        {
            StatusMessage = DatabaseErrorMessages.ForLoad(ex);
        }
    }

    public override async Task LoadAsync()
    {
        try
        {
            var filter = new CarFilter
            {
                Search = SearchText,
                BrandId = SelectedBrand?.Id,
                SupplierId = SelectedSupplier?.Id,
                DealershipId = SelectedDealership?.Id,
                Status = string.IsNullOrWhiteSpace(SelectedStatus) ? null : SelectedStatus,
                MinPrice = MinPrice,
                MaxPrice = MaxPrice,
                MinYear = MinYear,
                MaxYear = MaxYear
            };

            List<CarRecord> records = await _repository.GetFilteredAsync(filter);
            Items.Clear();
            foreach (CarRecord record in records)
            {
                Items.Add(record);
            }

            SelectedItem = Items.FirstOrDefault();
            StatusMessage = $"Найдено автомобилей: {Items.Count}";
        }
        catch (Exception ex)
        {
            StatusMessage = DatabaseErrorMessages.ForLoad(ex);
        }
    }

    private void ClearFilters()
    {
        SearchText = "";
        SelectedBrand = null;
        SelectedSupplier = null;
        SelectedDealership = null;
        SelectedStatus = null;
        MinPrice = null;
        MaxPrice = null;
        MinYear = null;
        MaxYear = null;
    }

    protected override void OnSelectedItemChanged(CarRecord? selectedItem)
    {
        _ = LoadSelectedHistoryAsync(selectedItem);
    }

    private async Task LoadSelectedHistoryAsync(CarRecord? selectedItem)
    {
        if (selectedItem is null || selectedItem.Id == 0)
        {
            SelectedHistory = new DataTable();
            return;
        }

        try
        {
            SelectedHistory = await _repository.GetHistoryAsync(selectedItem.Id);
        }
        catch
        {
            SelectedHistory = new DataTable();
        }
    }

    private static Task FillAsync(ObservableCollection<LookupItem> target, List<LookupItem> values)
    {
        target.Clear();
        foreach (LookupItem value in values)
        {
            target.Add(value);
        }

        return Task.CompletedTask;
    }
}
