using __P__.Application.Contracts.Persistence;

namespace __P__.Persistence.UnitsOfWork;

public class UnitOfWorkEFCore : IUnitOfWork
{
    private readonly __P__DbContext context;

    public UnitOfWorkEFCore(__P__DbContext context)
    {
        this.context = context;
    }

    public async Task Commit() => await context.SaveChangesAsync();

    /// <summary>Discards the tracked, unsaved changes.</summary>
    public Task Rollback()
    {
        context.ChangeTracker.Clear();
        return Task.CompletedTask;
    }
}
