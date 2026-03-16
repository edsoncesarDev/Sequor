using System.Reflection;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sequor.Application.UseCases.Order.Get;
using Sequor.Application.UseCases.Order.SetProduction;

namespace Sequor.Application.DependencyInjection;

public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        AddUseCases(services);
        AddMapster(services);
    }

    private static void AddUseCases(IServiceCollection services)
    {
        AddServicesOrder(services);
    }

    private static void AddServicesOrder(IServiceCollection services)
    {
        services.AddScoped<IGetOrders, GetOrders>();
        services.AddScoped<IRegisterProductionValidator, RegisterProductionValidator>();
        services.AddScoped<IRegisterProduction, RegisterProduction>();
    }

    private static void AddMapster(IServiceCollection services)
    {
        var config = new TypeAdapterConfig();
        config.Scan(Assembly.GetExecutingAssembly());

        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();
    }
}
