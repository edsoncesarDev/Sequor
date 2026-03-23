using System.Net.Mail;
using Sequor.Communication.Requests.Order;
using Sequor.Communication.Responses.Order;
using Sequor.Domain.Dtos;
using Sequor.Domain.Entities;
using Sequor.Domain.Repositories.Order;
using Sequor.Domain.Repositories.Production;
using Sequor.Domain.Repositories.User;
using Sequor.Domain.ValueObjects;
using Sequor.Exceptions;

namespace Sequor.Application.UseCases.Order.SetProduction;

public class RegisterProductionValidator : IRegisterProductionValidator
{
    private readonly IUserReadOnlyRepository _userRepository;
    private readonly IOrderReadOnlyRepository _orderRepository;
    private readonly IProductionReadOnlyRepository _productionRepository;

    public RegisterProductionValidator(
        IUserReadOnlyRepository userRepository,
        IOrderReadOnlyRepository orderRepository,
        IProductionReadOnlyRepository productionRepository)
    {
        _userRepository = userRepository;
        _orderRepository = orderRepository;
        _productionRepository = productionRepository;
    }

    public async Task<ResponseRegisteredProductionJson?> Validate(RequestSetProductionJson request)
    {
        var emailError = ValidateEmail(request.Email);
        if (emailError is not null)
            return emailError;

        var orderError = ValidateOrder(request.Order);
        if (orderError is not null)
            return orderError;

        var user = await _userRepository.GetByEmail(request.Email);
        if (user is null)
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.USER_NOT_REGISTERED);

        var order = await _orderRepository.GetByCode(request.Order);
        if (order is null)
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.ORDER_NOT_REGISTERED);

        var dateError = ValidateProductionDateTime(request, user);
        if (dateError is not null)
            return dateError;

        var quantityError = await ValidateQuantity(request, order);
        if (quantityError is not null)
            return quantityError;

        var materialError = ValidateMaterial(request, order);
        if (materialError is not null)
            return materialError;

        return ValidateCycleTime(request, order);
    }

    private static ResponseRegisteredProductionJson? ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.EMAIL_EMPTY);

        if (!MailAddress.TryCreate(email, out var addr) || addr.Address != email)
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.INVALID_EMAIL);

        return null;
    }

    private static ResponseRegisteredProductionJson? ValidateOrder(string? order)
    {
        if (string.IsNullOrWhiteSpace(order))
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.ORDER_COD_EMPTY);

        return null;
    }

    private static ResponseRegisteredProductionJson? ValidateProductionDateTime(RequestSetProductionJson request, User user)
    {
        if (string.IsNullOrWhiteSpace(request.ProductionDate))
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.POINTING_DATE_EMPTY);

        if (string.IsNullOrWhiteSpace(request.ProductionTime))
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.POINTING_TIME_EMPTY);

        if (!DateTime.TryParse($"{request.ProductionDate} {request.ProductionTime}", out var productionDateTime))
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.POINTING_DATA_INVALID);

        if (productionDateTime < user.InitialDate || (user.EndDate.HasValue && productionDateTime > user.EndDate.Value))
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.POINTING_DATA_INVALID);

        return null;
    }

    private async Task<ResponseRegisteredProductionJson?> ValidateQuantity(RequestSetProductionJson request, OrderDto order)
    {
        if (request.Quantity <= 0)
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.QUANTITY_INVALID);

        var totalProduced = await _productionRepository.GetTotalQuantityByOrderCode(request.Order);

        if (totalProduced + request.Quantity > order.Quantity)
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.QUANTITY_PRODUCED_INVALID);

        return null;
    }

    private static ResponseRegisteredProductionJson? ValidateMaterial(RequestSetProductionJson request, OrderDto order)
    {
        if (!order.Materials.Any(m => m.MaterialCode == request.MaterialCode))
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.MATERIAL_NOT_REGISTERED);

        return null;
    }

    private static ResponseRegisteredProductionJson? ValidateCycleTime(RequestSetProductionJson request, OrderDto order)
    {
        if (request.CycleTime <= 0)
            return ResponseRegisteredProductionJson.Error(ResourceMessagesExceptions.INVALID_CYCLE);

        if (request.CycleTime < order.CycleTime)
            return ResponseRegisteredProductionJson.Success(SequorConstants.PRODUCTION_REGISTERED_WITH_ALERT);

        return null;
    }
}
