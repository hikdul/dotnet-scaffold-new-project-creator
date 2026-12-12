using __P__.Application.Contracts.Repositories;
using Microsoft.EntityFrameworkCore;

namespace __P__.Persistence.Repositories;

/// <summary>
/// Generic EF Core repository. Entity-specific repositories derive from it.
/// It only tracks changes: call <c>IUnitOfWork.Commit()</c> to save them.
/// </summary>
public class Repository<T> : IRepository<T>
    where T : class
{
    protected readonly __P__DbContext Context;

    public Repository(__P__DbContext context)
    {
        Context = context;
    }

    public Task<T> Add(T entity)
    {
        Context.Add(entity);
        return Task.FromResult(entity);
    }

    public Task Delete(T entity)
    {
        Context.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<T>> GetAll() => await Context.Set<T>().ToListAsync();

    public async Task<T?> GetById(Guid id) => await Context.Set<T>().FindAsync(id);

    public Task<int> GetTotalAmountOfRecords() => Context.Set<T>().CountAsync();

    public Task Update(T entity)
    {
        Context.Update(entity);
        return Task.CompletedTask;
    }
}
