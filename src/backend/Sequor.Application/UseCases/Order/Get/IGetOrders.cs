using Sequor.Communication.Responses.Order;

namespace Sequor.Application.UseCases.Order.Get;

public interface IGetOrders
{
    Task<ResponseOrdersJson> Execute();
}
