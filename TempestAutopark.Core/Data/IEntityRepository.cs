using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public interface IEntityRepository<T> where T : IEntity
{
    string Title { get; }
    Task<List<T>> GetAllAsync(string? search = null);
    Task SaveAsync(T entity);
    Task DeleteAsync(T entity);
    T CreateNew();
}
