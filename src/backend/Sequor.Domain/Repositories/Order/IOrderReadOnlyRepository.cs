using Sequor.Domain.Dtos;

namespace Sequor.Domain.Repositories.Order;

public interface IOrderReadOnlyRepository
{
    Task<IList<OrderDto>> GetAllAsync();
    Task<OrderDto?> GetByCode(string order);
}
