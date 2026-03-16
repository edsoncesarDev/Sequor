namespace Sequor.Domain.Repositories.Production;

public interface IProductionWriteOnlyRepository
{
    Task Add(Domain.Entities.Production production);
}
