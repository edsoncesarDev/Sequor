using MapsterMapper;
using Sequor.Communication.Responses.Order;
using Sequor.Domain.Repositories.Production;

namespace Sequor.Application.UseCases.Order.GetProduction;

public class GetProductions : IGetProductions
{
    private readonly IProductionReadOnlyRepository _repository;
    private readonly IMapper _mapper;

    public GetProductions(IProductionReadOnlyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseProductionsJson> Execute(string email)
    {
        var productions = await _repository.GetByEmail(email);

        return new ResponseProductionsJson
        {
            Productions = _mapper.Map<IList<ResponseProductionJson>>(productions)
        };
    }
}
