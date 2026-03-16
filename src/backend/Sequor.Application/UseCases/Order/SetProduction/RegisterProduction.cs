using MapsterMapper;
using Sequor.Communication.Requests.Order;
using Sequor.Communication.Responses.Order;
using Sequor.Domain.Repositories.Production;
using Sequor.Domain.Repositories.UnitOfWork;
using Sequor.Domain.ValueObjects;
using CommunicationConstants = Sequor.Communication.ValueObjects.SequorConstants;

namespace Sequor.Application.UseCases.Order.SetProduction;

public class RegisterProduction : IRegisterProduction
{
    private readonly IRegisterProductionValidator _validator;
    private readonly IProductionWriteOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RegisterProduction(
        IRegisterProductionValidator validator, 
        IProductionWriteOnlyRepository repository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _validator = validator;
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ResponseRegisteredProductionJson> Execute(RequestSetProductionJson request)
    {
        var response = await _validator.Validate(request);

        if (response is not null && response.Type == CommunicationConstants.TYPE_ERROR)
            return response;

        var production = _mapper.Map<Domain.Entities.Production>(request);

        await _repository.Add(production);
        await _unitOfWork.Commit();

        return response is not null
            ? ResponseRegisteredProductionJson.Success(SequorConstants.PRODUCTION_REGISTERED_WITH_ALERT)
            : ResponseRegisteredProductionJson.Success(SequorConstants.PRODUCTION_REGISTERED);
    }
}
