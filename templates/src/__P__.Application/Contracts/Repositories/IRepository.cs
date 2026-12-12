namespace __P__.Application.Contracts.Repositories;

/// <summary>
/// Generic repository: the project convention. Entity-specific repositories
/// extend it (e.g. <c>IRepositoryCatalogItem : IRepository&lt;CatalogItem&gt;</c>).
/// Changes are saved through <see cref="Persistence.IUnitOfWork"/>.
/// </summary>
public interface IRepository<T>
    where T : class
{
    Task<T?> GetById(Guid id);
    Task<IEnumerable<T>> GetAll();
    Task<T> Add(T entity);
    Task Update(T entity);
    Task Delete(T entity);
    Task<int> GetTotalAmountOfRecords();
}
