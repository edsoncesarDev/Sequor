using Sequor.Communication.Requests.Order;
using Sequor.Communication.Responses.Order;
using Sequor.Domain.Repositories.Order;
using Sequor.Domain.Repositories.User;
using Sequor.Domain.ValueObjects;
using Sequor.Exceptions;

namespace Sequor.Application.UseCases.Order.SetProduction;

public class RegisterProduction : IRegisterProduction
{
    private readonly IUserReadOnlyRepository _userRepository;
    private readonly IOrderReadOnlyRepository _orderRepository;
   
    public RegisterProduction(
        IUserReadOnlyRepository userRepository, 
        IOrderReadOnlyRepository orderRepository)
    {
        _userRepository = userRepository;
        _orderRepository = orderRepository;
    }

    public async Task<ResponseRegisteredProductionJson> Execute(RequestSetProductionJson request)
    {
        var (result, response) = await Validate(request);

        if (!result && response is not null)
            return response;

        return ResponseRegisteredProductionJson.Success(
            string.IsNullOrWhiteSpace(response?.Description)
            ? SequorConstants.PRODUCTION_REGISTERED
            : response.Description
        );
    }

    private async Task<(bool, ResponseRegisteredProductionJson?)> Validate(RequestSetProductionJson request)
    {
        var user = await _userRepository.GetByEmail(request.Email);

        var userExists = user is not null;

        if (!userExists)
        {
            return (!userExists, ResponseRegisteredProductionJson.Error(
                 ResourceMessagesExceptions.USER_NOT_REGISTERED
            ));
        }

        var productionDateTime = DateTime.Parse($"{request.ProductionDate} {request.ProductionTime}");

        if (productionDateTime < user!.InitialDate || productionDateTime > user!.EndDate)
        {
            return (!userExists, ResponseRegisteredProductionJson.Error(
                 ResourceMessagesExceptions.POINTING_DATA_INVALID
            ));
        }

        var order = await _orderRepository.GetByCode(request.Order);

        var orderExists = order is not null;

        if (!orderExists)
        {
            return (!orderExists, ResponseRegisteredProductionJson.Error(
                 ResourceMessagesExceptions.ORDER_NOT_REGISTERED
            ));
        }

        if (request.Quantity <= 0 && request.Quantity > order!.Quantity)
        {
            return (false, ResponseRegisteredProductionJson.Error(
                 ResourceMessagesExceptions.QUANTITY_INVALID
            ));
        }

        var materialExists = order!.Materials.Any(m => m.MaterialCode == request.MaterialCode);

        if (!materialExists)
        {
            return (materialExists, ResponseRegisteredProductionJson.Error(
                 ResourceMessagesExceptions.MATERIAL_NOT_REGISTERED
            ));
        }

        if (request.CycleTime <= 0)
        {
            return (false, ResponseRegisteredProductionJson.Error(
                 ResourceMessagesExceptions.INVALID_CYCLE
            ));
        }

        if (request.CycleTime < order.CycleTime)
        {
            return (true, ResponseRegisteredProductionJson.Success(
                 SequorConstants.PRODUCTION_REGISTERED_WITH_ALERT
            ));
        }

        return (true, null);
    }
}
