using MapsterMapper;
using Sequor.Communication.Responses.Order;
using Sequor.Domain.Repositories.Order;

namespace Sequor.Application.UseCases.Order.Get;

public class GetOrders : IGetOrders
{
    private readonly IReadOnlyOrder _repository;
    private readonly IMapper _mapper;

    public GetOrders(IReadOnlyOrder repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseOrdersJson> Execute()
    {
        var orders = await _repository.GetAllAsync();

        return new ResponseOrdersJson
        {
            Orders = _mapper.Map<IList<ResponseOrderJson>>(orders)
        };
    }
}
