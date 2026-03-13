using Mapster;
using Sequor.Communication.Responses.Material;
using Sequor.Communication.Responses.Order;
using Sequor.Domain.Dtos;

namespace Sequor.Application.Services.Mappings;

public class MappingConfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<OrderDto, ResponseOrderJson>();
        config.NewConfig<MaterialDto, ResponseMaterialJson>();
    }
}
