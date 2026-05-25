using TempestAutopark.Core.Data;
using TempestAutopark.Core.Models;
using TempestAutopark.Core.ViewModels;

namespace TempestAutopark.Tests.ViewModels;

public class CrudViewModelTests
{
    [Fact]
    public async Task CrudViewModel_loads_adds_saves_and_deletes_items_through_repository()
    {
        var repository = new FakeSupplierRepository();
        var viewModel = new CrudViewModel<Supplier>(repository);

        await viewModel.LoadAsync();
        Assert.Equal(2, viewModel.Items.Count);

        viewModel.AddNew();
        Assert.Equal(3, viewModel.Items.Count);
        Assert.Equal("Новый поставщик", viewModel.SelectedItem?.Name);

        await viewModel.SaveSelectedAsync();
        Assert.Single(repository.Saved);
        Assert.Equal("Новый поставщик", repository.Saved[0].Name);

        await viewModel.DeleteSelectedAsync();
        Assert.Single(repository.Deleted);
        Assert.Equal(2, viewModel.Items.Count);
    }

    private sealed class FakeSupplierRepository : IEntityRepository<Supplier>
    {
        public List<Supplier> Saved { get; } = [];
        public List<Supplier> Deleted { get; } = [];

        public string Title => "Поставщики";

        public Task<List<Supplier>> GetAllAsync(string? search = null)
        {
            return Task.FromResult(new List<Supplier>
            {
                new() { Id = 1, Name = "Поставщик 1" },
                new() { Id = 2, Name = "Поставщик 2" }
            });
        }

        public Task SaveAsync(Supplier entity)
        {
            Saved.Add(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Supplier entity)
        {
            Deleted.Add(entity);
            return Task.CompletedTask;
        }

        public Supplier CreateNew() => new() { Name = "Новый поставщик" };
    }
}
