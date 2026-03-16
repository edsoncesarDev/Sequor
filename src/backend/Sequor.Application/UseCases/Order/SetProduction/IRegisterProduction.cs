using Sequor.Communication.Requests.Order;
using Sequor.Communication.Responses.Order;

namespace Sequor.Application.UseCases.Order.SetProduction;

public interface IRegisterProduction
{
    Task<ResponseRegisteredProductionJson> Execute(RequestSetProductionJson request);
}
