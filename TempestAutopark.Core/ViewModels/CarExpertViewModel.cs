using System.Globalization;
using System.Runtime.CompilerServices;
using MySqlConnector;
using TempestAutopark.Core.Data;
using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.ViewModels;

public sealed class CarExpertViewModel : ViewModelBase
{
    private readonly Func<decimal, string?, bool, Task<List<CarCandidate>>> _getCandidates;
    private string _budget = "2 500 000";
    private DrivingScenario _scenario = CarExpert.Scenarios[0];
    private BuyerPriority _priority = CarExpert.Priorities[0];
    private string _transmission = "Любая";
    private bool _includeElectric;
    private IReadOnlyList<CarRecommendation> _results = [];
    private CarRecommendation? _selected;
    private string _statusMessage = "";
    private int _revision;

    public CarExpertViewModel(Func<decimal, string?, bool, Task<List<CarCandidate>>> getCandidates)
    {
        _getCandidates = getCandidates;
        RecommendCommand = new AsyncRelayCommand(RecommendAsync);
    }

    public AsyncRelayCommand RecommendCommand { get; }
    public IReadOnlyList<DrivingScenario> Scenarios => CarExpert.Scenarios;
    public IReadOnlyList<BuyerPriority> Priorities => CarExpert.Priorities;
    public IReadOnlyList<string> Transmissions { get; } = ["Любая", "Автомат", "Робот", "Механика"];

    public string Budget
    {
        get => _budget;
        set => ChangeAnswer(ref _budget, value);
    }

    public DrivingScenario Scenario
    {
        get => _scenario;
        set => ChangeAnswer(ref _scenario, value);
    }

    public BuyerPriority Priority
    {
        get => _priority;
        set => ChangeAnswer(ref _priority, value);
    }

    public string Transmission
    {
        get => _transmission;
        set => ChangeAnswer(ref _transmission, value);
    }

    public bool IncludeElectric
    {
        get => _includeElectric;
        set => ChangeAnswer(ref _includeElectric, value);
    }

    public IReadOnlyList<CarRecommendation> Results
    {
        get => _results;
        private set => SetProperty(ref _results, value);
    }

    public CarRecommendation? Selected
    {
        get => _selected;
        set => SetProperty(ref _selected, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    private void ChangeAnswer<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        if (SetProperty(ref field, value, property))
        {
            _revision++;
            Selected = null;
            Results = [];
            StatusMessage = "Условия изменились. Нажмите «Подобрать».";
        }
    }

    private async Task RecommendAsync()
    {
        Selected = null;
        Results = [];
        string amount = Budget.Replace(" ", "").Replace("\u00a0", "").Replace("\u202f", "");
        if (!decimal.TryParse(amount, NumberStyles.None, CultureInfo.InvariantCulture, out decimal budget) || budget <= 0)
        {
            StatusMessage = "Введите бюджет в целых рублях больше нуля.";
            return;
        }

        int revision = _revision;
        StatusMessage = "Проверяем наличие автомобилей…";
        List<CarCandidate> cars;
        try
        {
            cars = await _getCandidates(budget, Transmission == "Любая" ? null : Transmission, IncludeElectric);
        }
        catch (MySqlException ex)
        {
            if (revision == _revision)
            {
                StatusMessage = DatabaseErrorMessages.ForLoad(ex);
            }
            return;
        }

        if (revision != _revision) return;
        if (cars.Count == 0)
        {
            StatusMessage = "Нет машин в наличии по этим условиям. Измените бюджет, коробку или тип топлива.";
            return;
        }

        Results = CarExpert.Rank(cars, budget, Scenario, Priority);
        Selected = Results[0];
        StatusMessage = $"В наличии по вашим условиям: {cars.Count}. Показано: {Results.Count}.";
    }
}
