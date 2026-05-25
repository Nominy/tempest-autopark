using System.Windows.Input;
using TempestAutopark.Core.Data;
using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.ViewModels;

public sealed class DashboardViewModel : ViewModelBase
{
    private readonly DashboardRepository _repository;
    private DashboardSummary _summary = new();
    private string _statusMessage = "Готово";

    public DashboardViewModel(DashboardRepository repository)
    {
        _repository = repository;
        RefreshCommand = new AsyncRelayCommand(RefreshAsync);
    }

    public DashboardSummary Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public ICommand RefreshCommand { get; }

    public async Task RefreshAsync()
    {
        try
        {
            Summary = await _repository.GetSummaryAsync();
            StatusMessage = "Показатели обновлены.";
        }
        catch (Exception ex)
        {
            StatusMessage = DatabaseErrorMessages.ForLoad(ex);
        }
    }
}
