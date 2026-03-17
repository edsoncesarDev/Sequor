using Sequor.Communication.Responses.Order;

namespace Sequor.Application.UseCases.Order.GetProduction;

public interface IGetProductions
{
    Task<ResponseProductionsJson> Execute(string email);
}
