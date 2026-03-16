namespace Sequor.Domain.Repositories.Production;

public interface IProductionReadOnlyRepository
{
    Task<IList<Domain.Entities.Production>> GetAllAsync();
    Task<decimal> GetTotalQuantityByOrderCodeAsync(string orderCode);
}
