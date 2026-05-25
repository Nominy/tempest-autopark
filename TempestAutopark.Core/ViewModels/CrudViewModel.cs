using System.Collections.ObjectModel;
using System.Windows.Input;
using TempestAutopark.Core.Data;
using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.ViewModels;

public class CrudViewModel<T> : ViewModelBase where T : class, IEntity
{
    private readonly IEntityRepository<T> _repository;
    private T? _selectedItem;
    private string _searchText = "";
    private string _statusMessage = "Готово";

    public CrudViewModel(IEntityRepository<T> repository)
    {
        _repository = repository;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        AddCommand = new RelayCommand(AddNew);
        SaveCommand = new AsyncRelayCommand(SaveSelectedAsync, () => SelectedItem is not null);
        DeleteCommand = new AsyncRelayCommand(DeleteSelectedAsync, () => SelectedItem is not null);
    }

    public string Title => _repository.Title;
    public ObservableCollection<T> Items { get; } = [];

    public T? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (SetProperty(ref _selectedItem, value))
            {
                RaiseCommandStates();
                OnSelectedItemChanged(value);
            }
        }
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        protected set => SetProperty(ref _statusMessage, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }

    public virtual async Task LoadAsync()
    {
        try
        {
            List<T> records = await _repository.GetAllAsync(SearchText);
            Items.Clear();
            foreach (T record in records)
            {
                Items.Add(record);
            }

            SelectedItem = Items.FirstOrDefault();
            StatusMessage = $"Загружено записей: {Items.Count}";
        }
        catch (Exception ex)
        {
            StatusMessage = DatabaseErrorMessages.ForLoad(ex);
        }
    }

    public void AddNew()
    {
        T entity = _repository.CreateNew();
        Items.Insert(0, entity);
        SelectedItem = entity;
        StatusMessage = "Добавлена новая строка. Заполните поля и нажмите Сохранить.";
    }

    public async Task SaveSelectedAsync()
    {
        if (SelectedItem is null)
        {
            StatusMessage = "Выберите строку для сохранения.";
            return;
        }

        try
        {
            await _repository.SaveAsync(SelectedItem);
            StatusMessage = "Запись сохранена.";
        }
        catch (Exception ex)
        {
            StatusMessage = DatabaseErrorMessages.ForSave(ex);
        }
    }

    public async Task DeleteSelectedAsync()
    {
        if (SelectedItem is null)
        {
            StatusMessage = "Выберите строку для удаления.";
            return;
        }

        try
        {
            T deleted = SelectedItem;
            await _repository.DeleteAsync(deleted);
            Items.Remove(deleted);
            SelectedItem = Items.FirstOrDefault();
            StatusMessage = "Запись удалена.";
        }
        catch (Exception ex)
        {
            StatusMessage = DatabaseErrorMessages.ForDelete(Title, ex);
        }
    }

    private void RaiseCommandStates()
    {
        if (SaveCommand is AsyncRelayCommand save)
        {
            save.RaiseCanExecuteChanged();
        }

        if (DeleteCommand is AsyncRelayCommand delete)
        {
            delete.RaiseCanExecuteChanged();
        }
    }

    protected virtual void OnSelectedItemChanged(T? selectedItem)
    {
    }
}
