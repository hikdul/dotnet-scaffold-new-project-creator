namespace __P__.Application.Contracts.Persistence;

/// <summary>Saves every change of one application operation at once.</summary>
public interface IUnitOfWork
{
    Task Commit();
    Task Rollback();
}
