using Sequor.Domain.Dtos;

namespace Sequor.Domain.Repositories.Order;

public interface IReadOnlyOrder
{
    Task<IList<OrderDto>> GetAllAsync();
}
