using System.Windows.Input;
using TempestAutopark.Core.Configuration;
using TempestAutopark.Core.Data;

namespace TempestAutopark.Core.ViewModels;

public sealed class SettingsViewModel : ViewModelBase
{
    private readonly string _configPath;
    private string _statusMessage = "Готово";

    public SettingsViewModel(DatabaseConfig config, string configPath)
    {
        Config = config;
        _configPath = configPath;
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        TestConnectionCommand = new AsyncRelayCommand(TestConnectionAsync);
    }

    public DatabaseConfig Config { get; }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand TestConnectionCommand { get; }

    public async Task SaveAsync()
    {
        await Config.SaveAsync(_configPath);
        StatusMessage = $"Настройки сохранены: {_configPath}";
    }

    public async Task TestConnectionAsync()
    {
        try
        {
            var factory = new MySqlConnectionFactory(Config);
            await factory.TestConnectionAsync();
            StatusMessage = "Подключение успешно.";
        }
        catch (Exception ex)
        {
            StatusMessage = DatabaseErrorMessages.ForLoad(ex);
        }
    }
}
