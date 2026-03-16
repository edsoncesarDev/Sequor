using Mapster;
using Sequor.Communication.Requests.Order;
using Sequor.Communication.Responses.Material;
using Sequor.Communication.Responses.Order;
using Sequor.Domain.Dtos;
using Sequor.Domain.Entities;
using System.Globalization;

namespace Sequor.Application.Services.Mappings;

public class MappingConfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<OrderDto, ResponseOrderJson>()
            .Map(dest => dest.CycleTime, src => decimal.Parse(src.CycleTime.ToString("G29"), CultureInfo.InvariantCulture));
        config.NewConfig<MaterialDto, ResponseMaterialJson>();
        config.NewConfig<RequestSetProductionJson, Production>()
            .Map(dest => dest.OrderCode, src => src.Order)
            .Map(dest => dest.Date, src => DateTime.Parse($"{src.ProductionDate} {src.ProductionTime}"));
        config.NewConfig<Production, ResponseProductionJson>()
            .Map(dest => dest.Order, src => src.OrderCode)
            .Map(dest => dest.Date, src => src.Date.ToString("M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture))
            .Map(dest => dest.Quantity, src => decimal.Parse(src.Quantity.ToString("G29"), CultureInfo.InvariantCulture))
            .Map(dest => dest.CycleTime, src => decimal.Parse(src.CycleTime.ToString("G29"), CultureInfo.InvariantCulture));
    }
}
