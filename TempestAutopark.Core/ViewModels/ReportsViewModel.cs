using System.Collections.ObjectModel;
using System.Windows.Input;
using TempestAutopark.Core.Data;
using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.ViewModels;

public sealed class ReportsViewModel : ViewModelBase
{
    private readonly ReportsRepository _repository;
    private ReportTable? _selectedReport;
    private string _statusMessage = "Готово";

    public ReportsViewModel(ReportsRepository repository)
    {
        _repository = repository;
        RefreshCommand = new AsyncRelayCommand(RefreshAsync);
    }

    public ObservableCollection<ReportTable> Reports { get; } = [];

    public ReportTable? SelectedReport
    {
        get => _selectedReport;
        set => SetProperty(ref _selectedReport, value);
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
            List<ReportTable> reports = await _repository.GetReportsAsync();
            Reports.Clear();
            foreach (ReportTable report in reports)
            {
                Reports.Add(report);
            }

            SelectedReport = Reports.FirstOrDefault();
            StatusMessage = $"Отчетов загружено: {Reports.Count}";
        }
        catch (Exception ex)
        {
            StatusMessage = DatabaseErrorMessages.ForLoad(ex);
        }
    }
}
