using System.Collections.ObjectModel;
using System.Windows.Input;
using TempestAutopark.Core.Configuration;
using TempestAutopark.Core.Data;
using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private object? _currentPage;
    private NavigationItem? _selectedNavigation;
    private string _statusMessage = "Загрузка приложения...";

    public MainViewModel()
    {
        ConfigPath = Path.Combine(AppContext.BaseDirectory, "config.json");
        _ = InitializeAsync();
    }

    public ObservableCollection<NavigationItem> NavigationItems { get; } = [];

    public object? CurrentPage
    {
        get => _currentPage;
        private set => SetProperty(ref _currentPage, value);
    }

    public NavigationItem? SelectedNavigation
    {
        get => _selectedNavigation;
        set
        {
            if (SetProperty(ref _selectedNavigation, value) && value is not null)
            {
                CurrentPage = value.Page;
                _ = LoadPageAsync(value.Page);
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string ConfigPath { get; }

    public async Task InitializeAsync()
    {
        DatabaseConfig config = await DatabaseConfig.LoadOrCreateAsync(ConfigPath);
        var factory = new MySqlConnectionFactory(config);
        var lookups = new LookupRepository(factory);

        var dashboard = new DashboardViewModel(new DashboardRepository(factory));
        var carRepository = new CarRepository(factory);
        var cars = new CarsViewModel(carRepository, lookups);
        var expert = new CarExpertViewModel(carRepository.GetCandidatesAsync);
        var suppliers = new SuppliersViewModel(new SupplierRepository(factory));
        var dealerships = new DealershipsViewModel(new DealershipRepository(factory));
        var employees = new EmployeesViewModel(new EmployeeRepository(factory));
        var sales = new SalesViewModel(new SaleRepository(factory));
        var service = new ServiceRecordsViewModel(new ServiceRecordRepository(factory));
        var reports = new ReportsViewModel(new ReportsRepository(factory));
        var settings = new SettingsViewModel(config, ConfigPath);

        NavigationItems.Clear();
        AddPage("Дашборд", dashboard);
        AddPage("Автомобили", cars);
        AddPage("Экспертный подбор", expert);
        AddPage("Поставщики", suppliers);
        AddPage("Автосалоны", dealerships);
        AddPage("Сотрудники", employees);
        AddPage("Продажи", sales);
        AddPage("Сервис", service);
        AddPage("Отчеты", reports);
        AddPage("Настройки", settings);

        SelectedNavigation = NavigationItems.FirstOrDefault();
        StatusMessage = $"Конфиг: {ConfigPath}";

        await dashboard.RefreshAsync();
    }

    private void AddPage(string title, object page)
    {
        NavigationItems.Add(new NavigationItem(title, page));
    }

    private static async Task LoadPageAsync(object page)
    {
        switch (page)
        {
            case DashboardViewModel dashboard:
                await dashboard.RefreshAsync();
                break;
            case CarsViewModel cars:
                if (cars.Brands.Count == 0)
                {
                    await cars.LoadLookupsAsync();
                }

                await cars.LoadAsync();
                break;
            case CarExpertViewModel expert:
                await expert.RecommendCommand.ExecuteAsync();
                break;
            case SuppliersViewModel suppliers:
                await suppliers.LoadAsync();
                break;
            case DealershipsViewModel dealerships:
                await dealerships.LoadAsync();
                break;
            case EmployeesViewModel employees:
                await employees.LoadAsync();
                break;
            case SalesViewModel sales:
                await sales.LoadAsync();
                break;
            case ServiceRecordsViewModel service:
                await service.LoadAsync();
                break;
            case ReportsViewModel reports:
                await reports.RefreshAsync();
                break;
        }
    }
}

public sealed class NavigationItem
{
    public NavigationItem(string title, object page)
    {
        Title = title;
        Page = page;
        ActivateCommand = new RelayCommand(() => { });
    }

    public string Title { get; }
    public object Page { get; }
    public ICommand ActivateCommand { get; }
}
