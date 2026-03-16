using Mapster;
using Sequor.Communication.Requests.Order;
using Sequor.Communication.Responses.Material;
using Sequor.Communication.Responses.Order;
using Sequor.Domain.Dtos;
using Sequor.Domain.Entities;

namespace Sequor.Application.Services.Mappings;

public class MappingConfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<OrderDto, ResponseOrderJson>();
        config.NewConfig<MaterialDto, ResponseMaterialJson>();
        config.NewConfig<RequestSetProductionJson, Production>()
            .Map(dest => dest.OrderCode, src => src.Order)
            .Map(dest => dest.Date, src => DateTime.Parse($"{src.ProductionDate} {src.ProductionTime}"));

    }
}
