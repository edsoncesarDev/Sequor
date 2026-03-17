namespace Sequor.Domain.Repositories.Production;

public interface IProductionReadOnlyRepository
{
    Task<IList<Domain.Entities.Production>> GetByEmail(string email);
    Task<decimal> GetTotalQuantityByOrderCode(string orderCode);
}
