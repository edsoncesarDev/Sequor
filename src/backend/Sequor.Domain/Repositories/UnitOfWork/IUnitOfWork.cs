namespace Sequor.Domain.Repositories.UnitOfWork;

public interface IUnitOfWork
{
    Task Commit();
}
