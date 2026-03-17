using Sequor.Domain.Dtos;

namespace Sequor.Domain.Repositories.Order;

public interface IOrderReadOnlyRepository
{
    Task<IList<OrderDto>> GetAll();
    Task<OrderDto?> GetByCode(string order);
}
