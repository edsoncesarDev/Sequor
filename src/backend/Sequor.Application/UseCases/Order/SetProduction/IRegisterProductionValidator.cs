using Sequor.Communication.Requests.Order;
using Sequor.Communication.Responses.Order;

namespace Sequor.Application.UseCases.Order.SetProduction;

public interface IRegisterProductionValidator
{
    Task<ResponseRegisteredProductionJson?> Validate(RequestSetProductionJson request);
}
